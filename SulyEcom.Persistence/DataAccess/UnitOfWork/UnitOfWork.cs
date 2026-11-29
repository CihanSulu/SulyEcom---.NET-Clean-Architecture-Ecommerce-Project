using Microsoft.EntityFrameworkCore.Storage;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Persistence.DataAccess.Context;

namespace SulyEcom.Persistence.DataAccess.UnitOfWork
{
    public class UnitOfWork(AppDbContext _Db) : IUnitOfWork
    {
        private IDbContextTransaction? _Transaction;

        public async Task<int> CommitAsync()
        {
            return await _Db.SaveChangesAsync();
        }

        // Transaction açıkken yapılan SaveChanges ve ExecuteUpdate işlemleri, CommitTransaction'a kadar kesinleşmez
        public async Task BeginTransactionAsync()
        {
            _Transaction ??= await _Db.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_Transaction is null) return;
            await _Transaction.CommitAsync();
            await DisposeTransactionAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            if (_Transaction is null) return;
            await _Transaction.RollbackAsync();
            await DisposeTransactionAsync();
        }

        private async Task DisposeTransactionAsync()
        {
            await _Transaction!.DisposeAsync();
            _Transaction = null;
        }

        public void Dispose()
        {
            _Transaction?.Dispose();
            _Db.Dispose();
        }
    }
}
