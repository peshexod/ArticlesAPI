using ArticlesAPI.Core.DTOs;
using ArticlesAPI.Core.Entities;
using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Core.Utils;

namespace ArticlesAPI.Infrastructure.Services;

public class ArticleService : IArticleService
{
    private readonly IUnitOfWork _unitOfWork;

    public ArticleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ArticleDto> CreateArticleAsync(CreateArticleDto createDto)
    {
        return await _unitOfWork.ExecuteWithRetryAsync(async () =>
        {
            // Validate and process tags
            var processedTags = await ProcessTagsAsync(createDto.Tags);
            
            // Calculate tagset hash
            var tagIds = processedTags.Select(t => t.Id).ToList();
            var tagsetHash = TagsetHashCalculator.CalculateHash(tagIds);
            
            // Create article
            var article = new Article
            {
                Title = createDto.Title,
                CreatedAt = DateTime.UtcNow,
                TagsetHash = tagsetHash
            };
            
            await _unitOfWork.Articles.CreateAsync(article);
            await _unitOfWork.SaveChangesAsync();
            
            // Create article tags based on processed tags (duplicates removed)
            var articleTags = new List<ArticleTag>();
            for (int i = 0; i < processedTags.Count; i++)
            {
                articleTags.Add(new ArticleTag
                {
                    ArticleId = article.Id,
                    TagId = processedTags[i].Id,
                    TagOrder = i
                });
            }
            
            // Use the navigation property but ensure we're working with untracked entities
            article.ArticleTags = articleTags;
            await _unitOfWork.SaveChangesAsync();
            
            // Ensure section exists
            await EnsureSectionExistsAsync(tagsetHash, processedTags);
            
            return await GetArticleByIdAsync(article.Id) 
                ?? throw new InvalidOperationException("Failed to retrieve created article");
        });
    }

    public async Task<ArticleDto> UpdateArticleAsync(int id, UpdateArticleDto updateDto)
    {
        return await _unitOfWork.ExecuteWithRetryAsync(async () =>
        {
            var article = await _unitOfWork.Articles.GetByIdAsync(id);
            if (article == null)
                throw new ArgumentException($"Article with id {id} not found");
            
            // Process tags
            var processedTags = await ProcessTagsAsync(updateDto.Tags);
            
            // Calculate new tagset hash
            var tagIds = processedTags.Select(t => t.Id).ToList();
            var newTagsetHash = TagsetHashCalculator.CalculateHash(tagIds);
            
            // Update article
            article.Title = updateDto.Title;
            article.ModifiedAt = DateTime.UtcNow;
            article.TagsetHash = newTagsetHash;
            
            // Remove old article tags
            article.ArticleTags.Clear();
            
            // Create new article tags based on processed tags
            var newArticleTags = new List<ArticleTag>();
            for (int i = 0; i < processedTags.Count; i++)
            {
                newArticleTags.Add(new ArticleTag
                {
                    ArticleId = article.Id,
                    TagId = processedTags[i].Id,
                    TagOrder = i
                });
            }
            
            article.ArticleTags = newArticleTags;
            
            await _unitOfWork.SaveChangesAsync();
            
            // Ensure section exists for new tagset
            await EnsureSectionExistsAsync(newTagsetHash, processedTags);
            
            return await GetArticleByIdAsync(article.Id) 
                ?? throw new InvalidOperationException("Failed to retrieve updated article");
        });
    }

    public async Task<ArticleDto?> GetArticleByIdAsync(int id)
    {
        var article = await _unitOfWork.Articles.GetByIdAsync(id);
        if (article == null)
            return null;
        
        return new ArticleDto
        {
            Id = article.Id,
            Title = article.Title,
            CreatedAt = article.CreatedAt,
            ModifiedAt = article.ModifiedAt,
            Tags = article.ArticleTags
                .OrderBy(at => at.TagOrder)
                .Select(at => new TagDto
                {
                    Id = at.Tag.Id,
                    Name = at.Tag.Name,
                    Order = at.TagOrder
                })
                .ToList()
        };
    }

    public async Task DeleteArticleAsync(int id)
    {
        await _unitOfWork.ExecuteWithRetryAsync(async () =>
        {
            await _unitOfWork.Articles.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        });
    }

    public async Task<List<ArticleDto>> GetArticlesBySectionAsync(int sectionId)
    {
        var section = await _unitOfWork.Sections.GetByIdAsync(sectionId);
        if (section == null)
            return new List<ArticleDto>();
        
        var articles = await _unitOfWork.Articles.GetBySectionAsync(section.TagsetHash);
        
        return articles.Select(a => new ArticleDto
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
        }).ToList();
    }

    private async Task<List<Tag>> ProcessTagsAsync(List<string> tagNames)
    {
        // Remove duplicates and normalize
        var uniqueTagNames = tagNames
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        
        if (!uniqueTagNames.Any())
            throw new ArgumentException("At least one tag is required");
        
        // Get existing tags
        var existingTags = await _unitOfWork.Tags.GetByNamesAsync(uniqueTagNames);
        var existingTagNames = existingTags.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        
        // Create new tags
        var newTagNames = uniqueTagNames.Where(n => !existingTagNames.Contains(n)).ToList();
        var newTags = new List<Tag>();
        
        if (newTagNames.Any())
        {
            newTags = newTagNames.Select(name => new Tag { Name = name }).ToList();
            await _unitOfWork.Tags.CreateManyAsync(newTags);
            await _unitOfWork.SaveChangesAsync();
        }
        
        return existingTags.Concat(newTags).ToList();
    }

    private async Task EnsureSectionExistsAsync(string tagsetHash, List<Tag> tags)
    {
        var existingSection = await _unitOfWork.Sections.GetByTagsetHashAsync(tagsetHash);
        if (existingSection != null)
            return;
        
        // Create new section
        var sectionTitle = TagsetHashCalculator.GenerateSectionTitle(tags.Select(t => t.Name));
        var section = new Section
        {
            Title = sectionTitle,
            TagsetHash = tagsetHash
        };
        
        await _unitOfWork.Sections.CreateAsync(section);
        await _unitOfWork.SaveChangesAsync();
        
        // Create section tags
        var sectionTags = tags.Select(tag => new SectionTag
        {
            SectionId = section.Id,
            TagId = tag.Id
        }).ToList();
        
        section.SectionTags = sectionTags;
        await _unitOfWork.SaveChangesAsync();
    }
}
