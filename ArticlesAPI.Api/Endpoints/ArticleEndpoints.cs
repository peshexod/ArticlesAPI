using ArticlesAPI.Core.DTOs;
using ArticlesAPI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesAPI.Api.Endpoints;

public static class ArticleEndpoints
{
    public static void MapArticleEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/articles").WithTags("Articles");

        // GET /api/articles/{id}
        group.MapGet("/{id:int}", async (int id, IArticleService articleService) =>
        {
            var article = await articleService.GetArticleByIdAsync(id);
            return article is not null ? Results.Ok(article) : Results.NotFound();
        })
        .WithName("GetArticle")
        .WithSummary("Get article by ID")
        .WithDescription("Returns article with tags in the order specified by user during creation/editing");

        // POST /api/articles
        group.MapPost("/", async ([FromBody] CreateArticleDto createDto, IArticleService articleService) =>
        {
            try
            {
                var article = await articleService.CreateArticleAsync(createDto);
                return Results.Created($"/api/articles/{article.Id}", article);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateArticle")
        .WithSummary("Create new article")
        .WithDescription("Creates a new article with specified title and tags");

        // PUT /api/articles/{id}
        group.MapPut("/{id:int}", async (int id, [FromBody] UpdateArticleDto updateDto, IArticleService articleService) =>
        {
            try
            {
                var article = await articleService.UpdateArticleAsync(id, updateDto);
                return Results.Ok(article);
            }
            catch (ArgumentException ex)
            {
                return Results.NotFound(ex.Message);
            }
        })
        .WithName("UpdateArticle")
        .WithSummary("Update article")
        .WithDescription("Updates article title and tags");

        // DELETE /api/articles/{id}
        group.MapDelete("/{id:int}", async (int id, IArticleService articleService) =>
        {
            try
            {
                await articleService.DeleteArticleAsync(id);
                return Results.NoContent();
            }
            catch (ArgumentException ex)
            {
                return Results.NotFound(ex.Message);
            }
        })
        .WithName("DeleteArticle")
        .WithSummary("Delete article")
        .WithDescription("Deletes article by ID");
    }
}
