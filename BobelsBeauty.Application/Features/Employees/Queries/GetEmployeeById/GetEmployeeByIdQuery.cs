using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Employee;

namespace BobelsBeauty.Application.Features.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(Guid Id) : IQuery<EmployeeDto?>;
