using ArticlesAPI.Core.DTOs;

namespace ArticlesAPI.Core.Interfaces;

public interface IArticleService
{
    Task<ArticleDto> CreateArticleAsync(CreateArticleDto createDto);
    Task<ArticleDto> UpdateArticleAsync(int id, UpdateArticleDto updateDto);
    Task<ArticleDto?> GetArticleByIdAsync(int id);
    Task DeleteArticleAsync(int id);
    Task<List<ArticleDto>> GetArticlesBySectionAsync(int sectionId);
}

public interface ISectionService
{
    Task<List<SectionDto>> GetSectionsOrderedByArticleCountAsync();
    Task<SectionWithArticlesDto?> GetSectionWithArticlesAsync(int sectionId);
    Task CleanupEmptySectionsAsync();
}

public interface ITagService
{
    Task<List<TagDto>> GetAllTagsAsync();
    Task<TagDto?> GetTagByNameAsync(string name);
}
