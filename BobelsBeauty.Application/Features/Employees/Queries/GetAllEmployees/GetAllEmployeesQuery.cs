using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Employee;

namespace BobelsBeauty.Application.Features.Employees.Queries.GetAllEmployees;

public record GetAllEmployeesQuery(bool ActiveOnly = false) : IQuery<IEnumerable<EmployeeDto>>;
