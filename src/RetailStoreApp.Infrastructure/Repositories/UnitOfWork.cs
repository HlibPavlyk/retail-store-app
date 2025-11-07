using Microsoft.EntityFrameworkCore.Storage;
using RetailStoreApp.Application.Interfaces;
using RetailStoreApp.Domain.Entities;
using RetailStoreApp.Infrastructure.Persistence;

namespace RetailStoreApp.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly RetailStoreDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(RetailStoreDbContext context)
    {
        _context = context;
        Clients = new Repository<Client>(_context);
        Products = new Repository<Product>(_context);
        Purchases = new Repository<Purchase>(_context);
        PurchaseItems = new Repository<PurchaseItem>(_context);
    }

    public IRepository<Client> Clients { get; }
    public IRepository<Product> Products { get; }
    public IRepository<Purchase> Purchases { get; }
    public IRepository<PurchaseItem> PurchaseItems { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
