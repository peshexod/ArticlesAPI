using ArticlesAPI.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArticlesAPI.Infrastructure.Data;

public class ArticlesDbContext : DbContext
{
    public ArticlesDbContext(DbContextOptions<ArticlesDbContext> options) : base(options)
    {
    }

    public DbSet<Article> Articles { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<ArticleTag> ArticleTags { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<SectionTag> SectionTags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Tag entity
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tags");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(256)
                .IsRequired();
            
            // Unique constraint on lower case name
            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uq_tags_name");
        });

        // Configure Article entity
        modelBuilder.Entity<Article>(entity =>
        {
            entity.ToTable("articles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(256)
                .IsRequired();
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()");
            entity.Property(e => e.ModifiedAt)
                .HasColumnName("modified_at");
            entity.Property(e => e.TagsetHash)
                .HasColumnName("tagset_hash")
                .HasMaxLength(64);
            
            // Unique constraint on title
            entity.HasIndex(e => e.Title)
                .IsUnique()
                .HasDatabaseName("uq_title");
        });

        // Configure ArticleTag entity
        modelBuilder.Entity<ArticleTag>(entity =>
        {
            entity.ToTable("article_tags");
            entity.HasKey(e => new { e.ArticleId, e.TagId });
            entity.Property(e => e.ArticleId).HasColumnName("article_id");
            entity.Property(e => e.TagId).HasColumnName("tag_id");
            entity.Property(e => e.TagOrder).HasColumnName("tag_order");
            
            entity.HasOne(e => e.Article)
                .WithMany(e => e.ArticleTags)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Tag)
                .WithMany(e => e.ArticleTags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Section entity
        modelBuilder.Entity<Section>(entity =>
        {
            entity.ToTable("sections");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(1024)
                .IsRequired();
            entity.Property(e => e.TagsetHash)
                .HasColumnName("tagset_hash")
                .HasMaxLength(64)
                .IsRequired();
            
            // Unique constraint on tagset_hash
            entity.HasIndex(e => e.TagsetHash)
                .IsUnique();
        });

        // Configure SectionTag entity
        modelBuilder.Entity<SectionTag>(entity =>
        {
            entity.ToTable("section_tags");
            entity.HasKey(e => new { e.SectionId, e.TagId });
            entity.Property(e => e.SectionId).HasColumnName("section_id");
            entity.Property(e => e.TagId).HasColumnName("tag_id");
            
            entity.HasOne(e => e.Section)
                .WithMany(e => e.SectionTags)
                .HasForeignKey(e => e.SectionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Tag)
                .WithMany(e => e.SectionTags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Create indexes
        modelBuilder.Entity<ArticleTag>()
            .HasIndex(e => e.ArticleId)
            .HasDatabaseName("idx_article_tags_article");
    }
}
