using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Service;

namespace BobelsBeauty.Application.Features.Services.Queries.GetServicesByCategory;

public record GetServicesByCategoryQuery(Guid CategoryId) : IQuery<IEnumerable<ServiceDto>>;
