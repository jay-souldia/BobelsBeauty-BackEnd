using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Commands.UpdateService;

public class UpdateServiceHandler : IRequestHandler<UpdateServiceCommand, ServiceDto>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public UpdateServiceHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        // On charge le service SANS ses images : la mise à jour des champs scalaires se fait
        // sur l'entité suivie, et la galerie est gérée à part par ReplaceImagesAsync (qui
        // insère les nouvelles images via DbSet.Add pour éviter qu'EF ne les prenne pour
        // des lignes existantes à cause de leur Guid déjà généré).
        var entity = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Service avec l'ID {request.Id} introuvable.");

        entity.ServiceCategoryId = request.Dto.ServiceCategoryId;
        entity.Name = request.Dto.Name;
        entity.Description = request.Dto.Description;
        entity.ImageUrl = request.Dto.ImageUrl;
        entity.Price = request.Dto.Price;
        entity.DurationMinutes = request.Dto.DurationMinutes;
        entity.DisplayOrder = request.Dto.DisplayOrder;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        // Remplace la galerie et persiste (un seul SaveChanges enregistre aussi les
        // modifications scalaires de l'entité suivie ci-dessus). Renvoie le service rechargé.
        var refreshed = await _repository.ReplaceImagesAsync(request.Id, request.Dto.GalleryImageUrls);
        return _mapper.Map<ServiceDto>(refreshed);
    }
}
