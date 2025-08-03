using ArticlesAPI.Core.Interfaces;

namespace ArticlesAPI.Api.Endpoints;

public static class TagEndpoints
{
    public static void MapTagEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tags").WithTags("Tags");

        // GET /api/tags
        group.MapGet("/", async (ITagService tagService) =>
        {
            var tags = await tagService.GetAllTagsAsync();
            return Results.Ok(tags);
        })
        .WithName("GetAllTags")
        .WithSummary("Get all tags")
        .WithDescription("Returns list of all tags");

        // GET /api/tags/{name}
        group.MapGet("/{name}", async (string name, ITagService tagService) =>
        {
            var tag = await tagService.GetTagByNameAsync(name);
            return tag is not null ? Results.Ok(tag) : Results.NotFound();
        })
        .WithName("GetTagByName")
        .WithSummary("Get tag by name")
        .WithDescription("Returns tag by name (case-insensitive)");
    }
}
