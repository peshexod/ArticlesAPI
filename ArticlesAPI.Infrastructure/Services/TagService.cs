using ArticlesAPI.Core.DTOs;
using ArticlesAPI.Core.Interfaces;

namespace ArticlesAPI.Infrastructure.Services;

public class TagService : ITagService
{
    private readonly IUnitOfWork _unitOfWork;

    public TagService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<TagDto>> GetAllTagsAsync()
    {
        var tags = await _unitOfWork.Tags.GetAllAsync();
        
        return tags.Select(t => new TagDto
        {
            Id = t.Id,
            Name = t.Name,
            Order = 0 // Order is not relevant in this context
        }).ToList();
    }

    public async Task<TagDto?> GetTagByNameAsync(string name)
    {
        var tag = await _unitOfWork.Tags.GetByNameAsync(name);
        
        if (tag == null)
            return null;
        
        return new TagDto
        {
            Id = tag.Id,
            Name = tag.Name,
            Order = 0
        };
    }
}
