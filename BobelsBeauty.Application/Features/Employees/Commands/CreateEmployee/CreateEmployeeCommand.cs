using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Employee;

namespace BobelsBeauty.Application.Features.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(CreateEmployeeDto Dto) : ICommand<EmployeeDto>;
