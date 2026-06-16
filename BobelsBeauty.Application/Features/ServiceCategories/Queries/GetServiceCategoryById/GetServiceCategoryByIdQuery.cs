using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.ServiceCategory;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;

public record GetServiceCategoryByIdQuery(Guid Id) : IQuery<ServiceCategoryDto?>;
