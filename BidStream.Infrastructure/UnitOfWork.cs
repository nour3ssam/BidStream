using BidStream.Application.Interfaces;
using BidStream.Application.Interfaces.Repositories;
using BidStream.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BidStream.Infrastructure
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public Task BeginTransactionAsync(CancellationToken ct) => _context.Database.BeginTransactionAsync(ct);

        public Task CommitTransactionAsync(CancellationToken ct) => _context.Database.CommitTransactionAsync(ct);

        public Task RollbackTransactionAsync(CancellationToken ct) => _context.Database.RollbackTransactionAsync(ct);

        public Task<int> SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

    }
}
