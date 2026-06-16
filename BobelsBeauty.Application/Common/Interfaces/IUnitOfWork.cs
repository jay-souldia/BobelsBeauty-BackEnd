namespace BobelsBeauty.Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Exécute une suite d'écritures dans une transaction unique : tout est validé
    /// ensemble (commit) ou intégralement annulé (rollback) en cas d'exception.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
