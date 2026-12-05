using BidStream.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace BidStream.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken= default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    }
}
