using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.ServiceCategory;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public record UpdateServiceCategoryCommand(Guid Id, UpdateServiceCategoryDto Dto) : ICommand<ServiceCategoryDto>;
