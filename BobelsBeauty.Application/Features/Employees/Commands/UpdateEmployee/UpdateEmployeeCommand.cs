using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Employee;

namespace BobelsBeauty.Application.Features.Employees.Commands.UpdateEmployee;

public record UpdateEmployeeCommand(Guid Id, UpdateEmployeeDto Dto) : ICommand<EmployeeDto>;
