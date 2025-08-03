using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Core.Exceptions;
using ArticlesAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using Npgsql;

namespace ArticlesAPI.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ArticlesDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        ArticlesDbContext context,
        IArticleRepository articleRepository,
        ITagRepository tagRepository,
        ISectionRepository sectionRepository)
    {
        _context = context;
        Articles = articleRepository;
        Tags = tagRepository;
        Sections = sectionRepository;
    }

    public IArticleRepository Articles { get; }
    public ITagRepository Tags { get; }
    public ISectionRepository Sections { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, CancellationToken.None);
    }

    public async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, int maxRetries = 3)
    {
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                await BeginTransactionAsync();
                var result = await operation();
                await CommitTransactionAsync();
                return result;
            }
            catch (Exception ex) when (IsTransactionConflictException(ex) && attempt < maxRetries)
            {
                await RollbackTransactionAsync();
                
                // Exponential backoff with jitter
                var delay = TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt - 1) + Random.Shared.Next(0, 100));
                await Task.Delay(delay);
                
                continue;
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }
        
        throw new TransactionConflictException("Maximum retry attempts exceeded due to transaction conflicts");
    }

    public async Task ExecuteWithRetryAsync(Func<Task> operation, int maxRetries = 3)
    {
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                await BeginTransactionAsync();
                await operation();
                await CommitTransactionAsync();
                return;
            }
            catch (Exception ex) when (IsTransactionConflictException(ex) && attempt < maxRetries)
            {
                await RollbackTransactionAsync();
                
                // Exponential backoff with jitter
                var delay = TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt - 1) + Random.Shared.Next(0, 100));
                await Task.Delay(delay);
                
                continue;
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }
        
        throw new TransactionConflictException("Maximum retry attempts exceeded due to transaction conflicts");
    }

    private static bool IsTransactionConflictException(Exception ex)
    {
        return ex switch
        {
            PostgresException pgEx => pgEx.SqlState == "40001" || // serialization_failure
                                     pgEx.SqlState == "40P01",   // deadlock_detected
            _ when ex.InnerException is PostgresException innerPgEx => 
                innerPgEx.SqlState == "40001" || innerPgEx.SqlState == "40P01",
            _ => false
        };
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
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
