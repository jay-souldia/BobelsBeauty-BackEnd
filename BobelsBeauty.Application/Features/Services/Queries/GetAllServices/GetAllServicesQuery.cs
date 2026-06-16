using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Service;

namespace BobelsBeauty.Application.Features.Services.Queries.GetAllServices;

public record GetAllServicesQuery(bool ActiveOnly = true) : IQuery<IEnumerable<ServiceDto>>;
