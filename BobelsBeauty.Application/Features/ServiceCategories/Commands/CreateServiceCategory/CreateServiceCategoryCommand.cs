using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.ServiceCategory;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public record CreateServiceCategoryCommand(CreateServiceCategoryDto Dto) : ICommand<ServiceCategoryDto>;
