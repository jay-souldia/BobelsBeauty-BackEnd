using AutoMapper;
using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Common.Settings;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BobelsBeauty.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(CreateOrderDto Dto) : ICommand<OrderDto>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPaymentAttemptRepository _paymentAttemptRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPaymentService _paymentService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ShippingSettings _shippingSettings;
    private readonly IMapper _mapper;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IGiftCardRepository giftCardRepository,
        ICustomerRepository customerRepository,
        IPaymentAttemptRepository paymentAttemptRepository,
        ICurrentUserService currentUserService,
        IPaymentService paymentService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager,
        IOptions<ShippingSettings> shippingSettings,
        IMapper mapper)
    {
        _orderRepository          = orderRepository;
        _productRepository        = productRepository;
        _giftCardRepository       = giftCardRepository;
        _customerRepository       = customerRepository;
        _paymentAttemptRepository = paymentAttemptRepository;
        _currentUserService       = currentUserService;
        _paymentService           = paymentService;
        _unitOfWork               = unitOfWork;
        _userManager              = userManager;
        _shippingSettings         = shippingSettings.Value;
        _mapper                   = mapper;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // ── 1. Résoudre le client depuis le JWT ──────────────────────────────
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("Utilisateur non authentifié.");

        var customer = await _customerRepository.GetByUserIdAsync(userId);
        if (customer is null)
        {
            var appUser = await _userManager.FindByIdAsync(userId)
                ?? throw new KeyNotFoundException("Compte utilisateur introuvable.");

            customer = new Customer
            {
                FirstName   = appUser.FirstName ?? "",
                LastName    = appUser.LastName  ?? "",
                Email       = appUser.Email!,
                PhoneNumber = appUser.PhoneNumber,
                UserId      = userId
            };
            customer = await _customerRepository.AddAsync(customer);
        }

        // ── 2. Valider chaque ligne et la construire (sans rien écrire) ──────
        //    Produits : contrôle du stock. Cartes cadeaux : aucun stock.
        var orderItems     = new List<OrderItem>();
        var stockToDecrement = new List<(Product Product, int Quantity)>();
        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
                throw new InvalidOperationException("Quantité invalide.");

            if (item.ItemType == OrderItemType.GiftCard)
            {
                if (item.GiftCardId is null)
                    throw new InvalidOperationException("Identifiant de carte cadeau manquant.");

                var giftCard = await _giftCardRepository.GetByIdAsync(item.GiftCardId.Value)
                    ?? throw new InvalidOperationException(
                        $"La carte cadeau '{item.GiftCardId}' n'existe pas.");

                if (!giftCard.IsActive)
                    throw new InvalidOperationException(
                        $"La carte cadeau '{giftCard.Name}' n'est plus disponible.");

                orderItems.Add(new OrderItem
                {
                    ItemType    = OrderItemType.GiftCard,
                    GiftCardId  = giftCard.Id,
                    ProductName = giftCard.Name,
                    UnitPrice   = giftCard.Price,
                    Quantity    = item.Quantity,
                    SubTotal    = giftCard.Price * item.Quantity
                });

                continue;
            }

            if (item.ProductId is null)
                throw new InvalidOperationException("Identifiant de produit manquant.");

            var product = await _productRepository.GetByIdAsync(item.ProductId.Value)
                ?? throw new InvalidOperationException(
                    $"Le produit '{item.ProductId}' n'existe pas.");

            if (!product.IsActive)
                throw new InvalidOperationException(
                    $"Le produit '{product.Name}' n'est plus disponible.");

            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException(
                    $"Stock insuffisant pour '{product.Name}'. Disponible : {product.StockQuantity}, demandé : {item.Quantity}.");

            orderItems.Add(new OrderItem
            {
                ItemType    = OrderItemType.Product,
                ProductId   = product.Id,
                ProductName = product.Name,
                UnitPrice   = product.Price,
                Quantity    = item.Quantity,
                SubTotal    = product.Price * item.Quantity
            });

            stockToDecrement.Add((product, item.Quantity));
        }

        // ── 3. Calculer le total côté serveur (jamais à partir du client) ────
        //    Les frais de port ne s'appliquent qu'aux articles physiques (produits).
        //    Les cartes cadeaux sont dématérialisées : elles n'engendrent aucun frais.
        var itemsTotal     = orderItems.Sum(i => i.SubTotal);
        var physicalTotal  = orderItems.Where(i => i.ItemType == OrderItemType.Product).Sum(i => i.SubTotal);
        var hasPhysical    = orderItems.Any(i => i.ItemType == OrderItemType.Product);
        var shippingFee    = _shippingSettings.CalculateFee(physicalTotal, hasPhysical);
        var totalAmount    = itemsTotal + shippingFee;

        // ── 4. Vérifier le paiement auprès de Stripe (source de vérité) ──────
        if (string.IsNullOrWhiteSpace(dto.PaymentIntentId))
            throw new BusinessRuleViolationException("Un paiement est requis pour valider la commande.");

        // Protection anti-rejeu : un PaymentIntent ne peut servir qu'une seule commande.
        if (await _orderRepository.ExistsByPaymentIntentIdAsync(dto.PaymentIntentId))
            throw new BusinessRuleViolationException("Ce paiement a déjà été utilisé pour une commande.");

        var verification = await _paymentService.VerifyPaymentAsync(dto.PaymentIntentId);
        if (!verification.Succeeded)
            throw new BusinessRuleViolationException("Le paiement n'a pas été confirmé par Stripe.");

        var expectedCents = PricingRules.ToCents(totalAmount);
        if (verification.AmountReceivedCents != expectedCents)
            throw new BusinessRuleViolationException(
                $"Montant payé incohérent. Attendu : {expectedCents} centimes, reçu : {verification.AmountReceivedCents} centimes.");

        // ── 5. Créer la commande ─────────────────────────────────────────────
        var orderNumber = $"BB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 20).ToUpperInvariant();

        var order = new Order
        {
            CustomerId      = customer.Id,
            OrderNumber     = orderNumber,
            Status          = OrderStatus.Processing,
            TotalAmount     = totalAmount,
            ShippingAddress = dto.ShippingAddress,
            DeliveryMethod  = dto.DeliveryMethod,
            PaymentStatus   = PaymentStatus.Paid,
            PaymentIntentId = dto.PaymentIntentId,
            Notes           = dto.Notes,
            Items           = orderItems
        };

        // ── 6. Écritures atomiques : décrément du stock + création commande ──
        //    Tout est validé ensemble ou annulé en bloc (transaction unique).
        Order created = null!;
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var (product, quantity) in stockToDecrement)
            {
                product.StockQuantity -= quantity;
                await _productRepository.UpdateAsync(product);
            }

            created = await _orderRepository.AddAsync(order);

            // Clôture de la tentative : ce PaymentIntent a bien produit sa commande.
            // Dans la même transaction que la commande, pour qu'un rollback ne laisse
            // pas une tentative marquée honorée sans commande en face.
            var attempt = await _paymentAttemptRepository.GetByPaymentIntentIdAsync(dto.PaymentIntentId);
            if (attempt is not null && attempt.MarkFulfilled())
                await _paymentAttemptRepository.UpdateAsync(attempt);
        }, cancellationToken);

        var full = await _orderRepository.GetByIdWithItemsAsync(created.Id);
        return _mapper.Map<OrderDto>(full!);
    }
}
