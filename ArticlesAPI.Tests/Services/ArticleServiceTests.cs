using ArticlesAPI.Core.DTOs;
using ArticlesAPI.Infrastructure.Repositories;
using ArticlesAPI.Infrastructure.Services;
using ArticlesAPI.Tests.Infrastructure;
using FluentAssertions;
using Xunit;

namespace ArticlesAPI.Tests.Services;

public class ArticleServiceTests : IDisposable
{
    private readonly ArticleService _articleService;
    private readonly UnitOfWork _unitOfWork;
    private readonly ArticlesAPI.Infrastructure.Data.ArticlesDbContext _context;

    public ArticleServiceTests()
    {
        _context = TestDbContextFactory.CreateInMemoryContext();
        
        var articleRepository = new ArticleRepository(_context);
        var tagRepository = new TagRepository(_context);
        var sectionRepository = new SectionRepository(_context);
        
        _unitOfWork = new UnitOfWork(_context, articleRepository, tagRepository, sectionRepository);
        _articleService = new ArticleService(_unitOfWork);
        
        TestDataSeeder.SeedTestData(_context);
        
        // Clear the change tracker to avoid entity tracking conflicts
        _context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task CreateArticleAsync_WithValidData_ShouldCreateArticleSuccessfully()
    {
        // Arrange
        var createDto = new CreateArticleDto
        {
            Title = "New Test Article",
            Tags = new List<string> { "C#", "Testing", "xUnit" }
        };

        // Act
        var result = await _articleService.CreateArticleAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("New Test Article");
        result.Tags.Should().HaveCount(3);
        result.Tags.Select(t => t.Name).Should().Contain(new[] { "C#", "Testing", "xUnit" });
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task CreateArticleAsync_WithDuplicateTags_ShouldRemoveDuplicates()
    {
        // Clear any tracked entities to avoid conflicts
        _context.ChangeTracker.Clear();
        
        // Arrange
        var createDto = new CreateArticleDto
        {
            Title = "Article with Duplicate Tags",
            Tags = new List<string> { "C#", "c#", "ASP.NET", "asp.net" }
        };

        // Act
        var result = await _articleService.CreateArticleAsync(createDto);

        // Assert
        result.Tags.Should().HaveCount(2);
        result.Tags.Select(t => t.Name.ToLower()).Distinct().Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateArticleAsync_WithEmptyTags_ShouldThrowArgumentException()
    {
        // Arrange
        var createDto = new CreateArticleDto
        {
            Title = "Article without Tags",
            Tags = new List<string>()
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _articleService.CreateArticleAsync(createDto));
    }

    [Fact]
    public async Task GetArticleByIdAsync_WithExistingId_ShouldReturnArticle()
    {
        // Arrange
        var existingId = 1;

        // Act
        var result = await _articleService.GetArticleByIdAsync(existingId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(existingId);
        result.Title.Should().Be("Getting Started with ASP.NET Core");
        result.Tags.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetArticleByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = 999;

        // Act
        var result = await _articleService.GetArticleByIdAsync(nonExistingId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateArticleAsync_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var updateDto = new UpdateArticleDto
        {
            Title = "Updated Article Title",
            Tags = new List<string> { "C#", "Updated" }
        };

        // Act
        var result = await _articleService.UpdateArticleAsync(1, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Updated Article Title");
        result.ModifiedAt.Should().NotBeNull();
        result.ModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        result.Tags.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateArticleAsync_WithNonExistingId_ShouldThrowArgumentException()
    {
        // Arrange
        var updateDto = new UpdateArticleDto
        {
            Title = "Updated Title",
            Tags = new List<string> { "C#" }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _articleService.UpdateArticleAsync(999, updateDto));
    }

    [Fact]
    public async Task DeleteArticleAsync_WithExistingId_ShouldDeleteSuccessfully()
    {
        // Act
        await _articleService.DeleteArticleAsync(1);

        // Assert
        var deletedArticle = await _articleService.GetArticleByIdAsync(1);
        deletedArticle.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
