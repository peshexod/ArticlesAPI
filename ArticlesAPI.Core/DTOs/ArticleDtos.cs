namespace ArticlesAPI.Core.DTOs;

public class CreateArticleDto
{
    public string Title { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}

public class UpdateArticleDto
{
    public string Title { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}

public class ArticleDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public List<TagDto> Tags { get; set; } = new();
}

public class TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
}

public class SectionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ArticlesCount { get; set; }
    public List<TagDto> Tags { get; set; } = new();
}

public class SectionWithArticlesDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<ArticleDto> Articles { get; set; } = new();
    public List<TagDto> Tags { get; set; } = new();
}
