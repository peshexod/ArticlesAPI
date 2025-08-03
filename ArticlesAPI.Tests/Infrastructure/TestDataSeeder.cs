using ArticlesAPI.Core.Entities;
using ArticlesAPI.Core.Utils;
using ArticlesAPI.Infrastructure.Data;

namespace ArticlesAPI.Tests.Infrastructure;

public static class TestDataSeeder
{
    public static void SeedTestData(ArticlesDbContext context)
    {
        // Clear existing data
        context.Articles.RemoveRange(context.Articles);
        context.Tags.RemoveRange(context.Tags);
        context.Sections.RemoveRange(context.Sections);
        context.SaveChanges();

        // Calculate proper hashes for test data
        var hash1 = TagsetHashCalculator.CalculateHash(new[] { 1, 2 }); // C#, ASP.NET
        var hash2 = TagsetHashCalculator.CalculateHash(new[] { 1, 3 }); // C#, Entity Framework

        // Seed tags
        var tags = new List<Tag>
        {
            new Tag { Id = 1, Name = "C#" },
            new Tag { Id = 2, Name = "ASP.NET" },
            new Tag { Id = 3, Name = "Entity Framework" },
            new Tag { Id = 4, Name = "PostgreSQL" },
            new Tag { Id = 5, Name = "Docker" }
        };

        context.Tags.AddRange(tags);
        context.SaveChanges();

        // Seed articles
        var articles = new List<Article>
        {
            new Article
            {
                Id = 1,
                Title = "Getting Started with ASP.NET Core",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                TagsetHash = hash1
            },
            new Article
            {
                Id = 2,
                Title = "Entity Framework Best Practices",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                ModifiedAt = DateTime.UtcNow.AddDays(-1),
                TagsetHash = hash2
            }
        };

        context.Articles.AddRange(articles);
        context.SaveChanges();

        // Seed article tags
        var articleTags = new List<ArticleTag>
        {
            new ArticleTag { ArticleId = 1, TagId = 1, TagOrder = 0 }, // C#
            new ArticleTag { ArticleId = 1, TagId = 2, TagOrder = 1 }, // ASP.NET
            new ArticleTag { ArticleId = 2, TagId = 1, TagOrder = 0 }, // C#
            new ArticleTag { ArticleId = 2, TagId = 3, TagOrder = 1 }  // Entity Framework
        };

        context.ArticleTags.AddRange(articleTags);
        context.SaveChanges();

        // Seed sections
        var sections = new List<Section>
        {
            new Section
            {
                Id = 1,
                Title = "ASP.NET, C#",
                TagsetHash = hash1
            },
            new Section
            {
                Id = 2,
                Title = "C#, Entity Framework",
                TagsetHash = hash2
            }
        };

        context.Sections.AddRange(sections);
        context.SaveChanges();

        // Seed section tags
        var sectionTags = new List<SectionTag>
        {
            new SectionTag { SectionId = 1, TagId = 1 }, // C#
            new SectionTag { SectionId = 1, TagId = 2 }, // ASP.NET
            new SectionTag { SectionId = 2, TagId = 1 }, // C#
            new SectionTag { SectionId = 2, TagId = 3 }  // Entity Framework
        };

        context.SectionTags.AddRange(sectionTags);
        context.SaveChanges();
    }
}
