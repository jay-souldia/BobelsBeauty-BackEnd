using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Employee;
using BobelsBeauty.Domain.Entities;
using MediatR;

namespace BobelsBeauty.Application.Features.Employees.Commands.CreateEmployee;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public CreateEmployeeHandler(IEmployeeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var entity = new Employee
        {
            FirstName = request.Dto.FirstName,
            LastName = request.Dto.LastName,
            Email = request.Dto.Email,
            PhoneNumber = request.Dto.PhoneNumber,
            Position = request.Dto.Position,
            Bio = request.Dto.Bio,
            ImageUrl = request.Dto.ImageUrl,
            DisplayOrder = request.Dto.DisplayOrder,
            IsActive = true
        };

        var created = await _repository.AddAsync(entity);
        return _mapper.Map<EmployeeDto>(created);
    }
}
