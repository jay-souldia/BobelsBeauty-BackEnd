using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Service;

namespace BobelsBeauty.Application.Features.Services.Queries.GetServiceById;

public record GetServiceByIdQuery(Guid Id) : IQuery<ServiceDto?>;
