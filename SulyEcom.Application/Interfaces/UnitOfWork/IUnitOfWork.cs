namespace SulyEcom.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> CommitAsync();

        // Birden fazla adımın (ör. stok düşme + sipariş kaydı) birlikte yazılması ya da birlikte geri alınması için
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
