using ArticlesAPI.Core.Entities;

namespace ArticlesAPI.Core.Interfaces;

public interface IArticleRepository
{
    Task<Article?> GetByIdAsync(int id);
    Task<Article> CreateAsync(Article article);
    Task<Article> UpdateAsync(Article article);
    Task DeleteAsync(int id);
    Task<List<Article>> GetBySectionAsync(string tagsetHash);
}

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(int id);
    Task<Tag?> GetByNameAsync(string name);
    Task<List<Tag>> GetByNamesAsync(List<string> names);
    Task<Tag> CreateAsync(Tag tag);
    Task<List<Tag>> CreateManyAsync(List<Tag> tags);
    Task<List<Tag>> GetAllAsync();
}

public interface ISectionRepository
{
    Task<Section?> GetByIdAsync(int id);
    Task<Section?> GetByTagsetHashAsync(string tagsetHash);
    Task<Section> CreateAsync(Section section);
    Task<List<Section>> GetOrderedByArticleCountAsync();
    Task DeleteEmptySectionsAsync();
}

public interface IUnitOfWork : IDisposable
{
    IArticleRepository Articles { get; }
    ITagRepository Tags { get; }
    ISectionRepository Sections { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, int maxRetries = 3);
    Task ExecuteWithRetryAsync(Func<Task> operation, int maxRetries = 3);
}
