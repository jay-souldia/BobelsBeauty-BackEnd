using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Employee;
using MediatR;

namespace BobelsBeauty.Application.Features.Employees.Commands.UpdateEmployee;

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public UpdateEmployeeHandler(IEmployeeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Employé avec l'ID {request.Id} introuvable.");

        entity.FirstName = request.Dto.FirstName;
        entity.LastName = request.Dto.LastName;
        entity.Email = request.Dto.Email;
        entity.PhoneNumber = request.Dto.PhoneNumber;
        entity.Position = request.Dto.Position;
        entity.Bio = request.Dto.Bio;
        entity.ImageUrl = request.Dto.ImageUrl;
        entity.DisplayOrder = request.Dto.DisplayOrder;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return _mapper.Map<EmployeeDto>(entity);
    }
}
