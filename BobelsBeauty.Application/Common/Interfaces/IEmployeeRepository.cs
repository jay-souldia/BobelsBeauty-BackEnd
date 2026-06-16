using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IEmployeeRepository : IGenericRepository<Employee>
{
    Task<IEnumerable<Employee>> GetActiveEmployeesAsync();
    Task<bool> ExistsWithEmailAsync(string email, Guid? excludeId = null);
}
