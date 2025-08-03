using ArticlesAPI.Core.Entities;
using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArticlesAPI.Infrastructure.Repositories;

public class SectionRepository : ISectionRepository
{
    private readonly ArticlesDbContext _context;

    public SectionRepository(ArticlesDbContext context)
    {
        _context = context;
    }

    public async Task<Section?> GetByIdAsync(int id)
    {
        return await _context.Sections
            .Include(s => s.SectionTags)
                .ThenInclude(st => st.Tag)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Section?> GetByTagsetHashAsync(string tagsetHash)
    {
        return await _context.Sections
            .Include(s => s.SectionTags)
                .ThenInclude(st => st.Tag)
            .FirstOrDefaultAsync(s => s.TagsetHash == tagsetHash);
    }

    public async Task<Section> CreateAsync(Section section)
    {
        _context.Sections.Add(section);
        return section;
    }

    public async Task<List<Section>> GetOrderedByArticleCountAsync()
    {
        return await _context.Sections
            .Include(s => s.SectionTags)
                .ThenInclude(st => st.Tag)
            .Select(s => new
            {
                Section = s,
                ArticleCount = _context.Articles.Count(a => a.TagsetHash == s.TagsetHash)
            })
            .OrderByDescending(x => x.ArticleCount)
            .Select(x => x.Section)
            .ToListAsync();
    }

    public async Task DeleteEmptySectionsAsync()
    {
        var emptySections = await _context.Sections
            .Where(s => !_context.Articles.Any(a => a.TagsetHash == s.TagsetHash))
            .ToListAsync();

        _context.Sections.RemoveRange(emptySections);
    }
}
