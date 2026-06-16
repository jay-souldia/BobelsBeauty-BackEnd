using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<Customer?> GetByUserIdAsync(string userId);
    Task<Customer?> GetByIdWithDetailsAsync(Guid id);
}
