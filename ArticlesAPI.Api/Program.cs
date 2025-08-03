using ArticlesAPI.Api.Endpoints;
using ArticlesAPI.Api.Middleware;
using ArticlesAPI.Core.Interfaces;
using ArticlesAPI.Infrastructure.Data;
using ArticlesAPI.Infrastructure.Repositories;
using ArticlesAPI.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Articles API", 
        Version = "v1",
        Description = "HTTP API для каталога статей с тегами и разделами"
    });
});

// Database configuration
builder.Services.AddDbContext<ArticlesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Host=localhost;Database=ArticlesDB;Username=postgres;Password=postgres"));

// Register repositories
builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ISectionRepository, SectionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register services
builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddScoped<ISectionService, SectionService>();
builder.Services.AddScoped<ITagService, TagService>();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Articles API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();
app.UseCors();

// Map API endpoints
app.MapArticleEndpoints();
app.MapSectionEndpoints();
app.MapTagEndpoints();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck")
   .WithSummary("Health check endpoint");

app.Run();
