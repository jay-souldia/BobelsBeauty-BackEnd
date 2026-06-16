using BobelsBeauty.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly BobelsBeautyDbContext _context;

    public UnitOfWork(BobelsBeautyDbContext context) => _context = context;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(
        Func<Task> operation, CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await operation();
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    public void Dispose() => _context.Dispose();
}
