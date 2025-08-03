using ArticlesAPI.Core.Interfaces;

namespace ArticlesAPI.Api.Endpoints;

public static class SectionEndpoints
{
    public static void MapSectionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sections").WithTags("Sections");

        // GET /api/sections
        group.MapGet("/", async (ISectionService sectionService) =>
        {
            var sections = await sectionService.GetSectionsOrderedByArticleCountAsync();
            return Results.Ok(sections);
        })
        .WithName("GetSections")
        .WithSummary("Get all sections")
        .WithDescription("Returns list of sections ordered by article count (descending)");

        // GET /api/sections/{id}
        group.MapGet("/{id:int}", async (int id, ISectionService sectionService) =>
        {
            var section = await sectionService.GetSectionWithArticlesAsync(id);
            return section is not null ? Results.Ok(section) : Results.NotFound();
        })
        .WithName("GetSectionWithArticles")
        .WithSummary("Get section with articles")
        .WithDescription("Returns section with list of articles sorted by modification/creation date (descending)");

        // GET /api/sections/{id}/articles
        group.MapGet("/{id:int}/articles", async (int id, IArticleService articleService) =>
        {
            var articles = await articleService.GetArticlesBySectionAsync(id);
            return Results.Ok(articles);
        })
        .WithName("GetArticlesBySection")
        .WithSummary("Get articles in section")
        .WithDescription("Returns articles that belong to the section, sorted by modification/creation date (descending)");

        // POST /api/sections/cleanup
        group.MapPost("/cleanup", async (ISectionService sectionService) =>
        {
            await sectionService.CleanupEmptySectionsAsync();
            return Results.Ok(new { message = "Empty sections cleaned up successfully" });
        })
        .WithName("CleanupEmptySections")
        .WithSummary("Cleanup empty sections")
        .WithDescription("Removes sections that have no articles");
    }
}
