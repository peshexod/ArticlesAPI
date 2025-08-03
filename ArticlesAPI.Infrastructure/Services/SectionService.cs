using ArticlesAPI.Core.DTOs;
using ArticlesAPI.Core.Interfaces;

namespace ArticlesAPI.Infrastructure.Services;

public class SectionService : ISectionService
{
    private readonly IUnitOfWork _unitOfWork;

    public SectionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SectionDto>> GetSectionsOrderedByArticleCountAsync()
    {
        var sections = await _unitOfWork.Sections.GetOrderedByArticleCountAsync();
        
        var result = new List<SectionDto>();
        
        foreach (var section in sections)
        {
            var articlesCount = (await _unitOfWork.Articles.GetBySectionAsync(section.TagsetHash)).Count;
            
            result.Add(new SectionDto
            {
                Id = section.Id,
                Title = section.Title,
                ArticlesCount = articlesCount,
                Tags = section.SectionTags
                    .OrderBy(st => st.Tag.Name)
                    .Select((st, index) => new TagDto
                    {
                        Id = st.Tag.Id,
                        Name = st.Tag.Name,
                        Order = index
                    })
                    .ToList()
            });
        }
        
        return result;
    }

    public async Task<SectionWithArticlesDto?> GetSectionWithArticlesAsync(int sectionId)
    {
        var section = await _unitOfWork.Sections.GetByIdAsync(sectionId);
        if (section == null)
            return null;
        
        var articles = await _unitOfWork.Articles.GetBySectionAsync(section.TagsetHash);
        
        return new SectionWithArticlesDto
        {
            Id = section.Id,
            Title = section.Title,
            Tags = section.SectionTags
                .OrderBy(st => st.Tag.Name)
                .Select((st, index) => new TagDto
                {
                    Id = st.Tag.Id,
                    Name = st.Tag.Name,
                    Order = index
                })
                .ToList(),
            Articles = articles.Select(a => new ArticleDto
            {
                Id = a.Id,
                Title = a.Title,
                CreatedAt = a.CreatedAt,
                ModifiedAt = a.ModifiedAt,
                Tags = a.ArticleTags
                    .OrderBy(at => at.TagOrder)
                    .Select(at => new TagDto
                    {
                        Id = at.Tag.Id,
                        Name = at.Tag.Name,
                        Order = at.TagOrder
                    })
                    .ToList()
            }).ToList()
        };
    }

    public async Task CleanupEmptySectionsAsync()
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Sections.DeleteEmptySectionsAsync();
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
