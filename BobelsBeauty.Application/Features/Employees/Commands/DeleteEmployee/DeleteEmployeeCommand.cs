using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Employees.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(Guid Id) : ICommand;
