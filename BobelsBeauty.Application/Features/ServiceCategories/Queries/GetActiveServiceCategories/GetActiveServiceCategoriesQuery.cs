using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.ServiceCategory;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetActiveServiceCategories;

public record GetActiveServiceCategoriesQuery() : IQuery<IEnumerable<ServiceCategoryDto>>;
