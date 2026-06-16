using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Common;
using BobelsBeauty.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly BobelsBeautyDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(BobelsBeautyDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.OrderByDescending(e => e.CreatedAt).ToListAsync();

    public virtual async Task<T?> GetByIdAsync(Guid id)
        => await _dbSet.FindAsync(id);

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public virtual async Task<bool> ExistsAsync(Guid id)
        => await _dbSet.AnyAsync(e => e.Id == id);

    public IQueryable<T> Query() => _dbSet.AsNoTracking();
}
