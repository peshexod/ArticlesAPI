using ArticlesAPI.Core.Entities;
using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArticlesAPI.Infrastructure.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly ArticlesDbContext _context;

    public ArticleRepository(ArticlesDbContext context)
    {
        _context = context;
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _context.Articles
            .Include(a => a.ArticleTags)
                .ThenInclude(at => at.Tag)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        _context.Articles.Add(article);
        return article;
    }

    public async Task<Article> UpdateAsync(Article article)
    {
        _context.Articles.Update(article);
        return article;
    }

    public async Task DeleteAsync(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article != null)
        {
            _context.Articles.Remove(article);
        }
    }

    public async Task<List<Article>> GetBySectionAsync(string tagsetHash)
    {
        return await _context.Articles
            .Include(a => a.ArticleTags)
                .ThenInclude(at => at.Tag)
            .Where(a => a.TagsetHash == tagsetHash)
            .OrderByDescending(a => a.ModifiedAt ?? a.CreatedAt)
            .ToListAsync();
    }
}
