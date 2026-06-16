using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.ServiceCategory;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetAllServiceCategories;

public record GetAllServiceCategoriesQuery() : IQuery<IEnumerable<ServiceCategoryDto>>;
