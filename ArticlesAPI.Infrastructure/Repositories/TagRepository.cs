using ArticlesAPI.Core.Entities;
using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArticlesAPI.Infrastructure.Repositories;

public class TagRepository : ITagRepository
{
    private readonly ArticlesDbContext _context;

    public TagRepository(ArticlesDbContext context)
    {
        _context = context;
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _context.Tags.FindAsync(id);
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        return await _context.Tags
            .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
    }

    public async Task<List<Tag>> GetByNamesAsync(List<string> names)
    {
        var lowerNames = names.Select(n => n.ToLower()).ToList();
        return await _context.Tags
            .Where(t => lowerNames.Contains(t.Name.ToLower()))
            .ToListAsync();
    }

    public async Task<Tag> CreateAsync(Tag tag)
    {
        _context.Tags.Add(tag);
        return tag;
    }

    public async Task<List<Tag>> CreateManyAsync(List<Tag> tags)
    {
        _context.Tags.AddRange(tags);
        return tags;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _context.Tags.OrderBy(t => t.Name).ToListAsync();
    }
}
