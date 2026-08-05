using AutoMapper;
using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Appointment;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CreateAppointment;

public class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPaymentAttemptRepository _paymentAttemptRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPaymentService _paymentService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public CreateAppointmentHandler(
        IAppointmentRepository appointmentRepository,
        IServiceRepository serviceRepository,
        ICustomerRepository customerRepository,
        IPaymentAttemptRepository paymentAttemptRepository,
        ICurrentUserService currentUserService,
        IPaymentService paymentService,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _appointmentRepository    = appointmentRepository;
        _serviceRepository        = serviceRepository;
        _customerRepository       = customerRepository;
        _paymentAttemptRepository = paymentAttemptRepository;
        _currentUserService       = currentUserService;
        _paymentService           = paymentService;
        _userManager              = userManager;
        _mapper                   = mapper;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // ── 1. Authentification requise ──────────────────────────────────────────
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("Vous devez être connecté pour réserver.");

        // ── 2. Résoudre ou créer le client depuis le JWT ─────────────────────────
        var customer = await _customerRepository.GetByUserIdAsync(userId);
        if (customer is null)
        {
            var appUser = await _userManager.FindByIdAsync(userId)
                ?? throw new KeyNotFoundException("Compte utilisateur introuvable.");

            try
            {
                customer = new Customer
                {
                    FirstName   = !string.IsNullOrWhiteSpace(dto.FirstName) ? dto.FirstName : appUser.FirstName ?? "",
                    LastName    = !string.IsNullOrWhiteSpace(dto.LastName)  ? dto.LastName  : appUser.LastName  ?? "",
                    Email       = appUser.Email!,
                    PhoneNumber = !string.IsNullOrWhiteSpace(dto.PhoneNumber) ? dto.PhoneNumber : appUser.PhoneNumber,
                    UserId      = userId
                };
                customer = await _customerRepository.AddAsync(customer);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true)
            {
                // Race condition : une requête parallèle a créé le profil client entre le
                // GetByUserIdAsync et le AddAsync. On relit le profil maintenant existant.
                customer = await _customerRepository.GetByUserIdAsync(userId)
                    ?? throw new InvalidOperationException("Profil client introuvable après création concurrente.");
            }
        }
        else
        {
            // Mise à jour des informations de contact si fournies
            if (!string.IsNullOrWhiteSpace(dto.FirstName))   customer.FirstName   = dto.FirstName;
            if (!string.IsNullOrWhiteSpace(dto.LastName))    customer.LastName    = dto.LastName;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) customer.PhoneNumber = dto.PhoneNumber;
            await _customerRepository.UpdateAsync(customer);
        }

        // ── 3. Charger la prestation ─────────────────────────────────────────────
        var service = await _serviceRepository.GetByIdAsync(dto.ServiceId)
            ?? throw new KeyNotFoundException($"Prestation introuvable.");

        if (!service.IsActive)
            throw new InvalidOperationException("Cette prestation n'est plus disponible.");

        // ── 4. Calculer l'heure de fin et contrôler la disponibilité ─────────────
        var endTime = dto.StartTime.AddMinutes(service.DurationMinutes);

        // Anti-double-réservation : refuser si le créneau de l'employé est déjà pris.
        if (await _appointmentRepository.HasOverlapAsync(dto.EmployeeId, dto.AppointmentDate, dto.StartTime, endTime))
            throw new SlotNotAvailableException(
                "Ce créneau vient d'être réservé. Merci de choisir un autre horaire.");

        // ── 5. Vérifier le paiement auprès de Stripe (source de vérité) ──────────
        if (string.IsNullOrWhiteSpace(dto.PaymentIntentId))
            throw new BusinessRuleViolationException("Un paiement est requis pour confirmer la réservation.");

        // Montant attendu calculé côté serveur (acompte 30 % ou prix total).
        var depositAmount  = PricingRules.Deposit(service.Price);
        var expectedAmount = dto.PaymentType == PaymentType.Deposit ? depositAmount : service.Price;
        var expectedCents  = PricingRules.ToCents(expectedAmount);

        var verification = await _paymentService.VerifyPaymentAsync(dto.PaymentIntentId);
        if (!verification.Succeeded)
            throw new BusinessRuleViolationException("Le paiement n'a pas été confirmé par Stripe.");

        // Un même PaymentIntent peut couvrir plusieurs rendez-vous (panier de réservation).
        // On vérifie que le cumul des RDV déjà créés + celui-ci ne dépasse pas le montant réellement payé.
        var alreadyConsumedCents = PricingRules.ToCents(
            await _appointmentRepository.GetTotalPaidByPaymentIntentAsync(dto.PaymentIntentId));
        if (alreadyConsumedCents + expectedCents > verification.AmountReceivedCents)
            throw new BusinessRuleViolationException("Le montant payé ne couvre pas cette réservation.");

        // ── 6. Créer le rendez-vous ──────────────────────────────────────────────
        var appointment = new Appointment
        {
            ServiceId       = dto.ServiceId,
            EmployeeId      = dto.EmployeeId,
            CustomerId      = customer.Id,
            AppointmentDate = dto.AppointmentDate,
            StartTime       = dto.StartTime,
            EndTime         = endTime,
            // Paiement vérifié → confirmé automatiquement
            Status          = AppointmentStatus.Confirmed,
            PaymentStatus   = PaymentStatus.Paid,
            PaymentType     = dto.PaymentType,
            PaymentIntentId = dto.PaymentIntentId,
            // Montant serveur (jamais celui transmis par le client)
            AmountPaid      = expectedAmount,
            PriceAtBooking  = service.Price,
            DurationAtBooking = service.DurationMinutes,
            CustomerNote    = dto.CustomerNote
        };

        var created = await _appointmentRepository.AddAsync(appointment);

        // Clôture de la tentative : ce PaymentIntent a bien produit un rendez-vous.
        // Un même paiement peut couvrir plusieurs RDV d'un panier ; la tentative porte
        // le paiement entier, elle est donc marquée dès le premier RDV créé.
        var attempt = await _paymentAttemptRepository.GetByPaymentIntentIdAsync(dto.PaymentIntentId);
        if (attempt is not null && attempt.MarkFulfilled())
            await _paymentAttemptRepository.UpdateAsync(attempt);

        var full    = await _appointmentRepository.GetByIdWithDetailsAsync(created.Id);
        return _mapper.Map<AppointmentDto>(full!);
    }
}
