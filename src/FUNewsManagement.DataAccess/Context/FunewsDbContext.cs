using FUNewsManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.Context;

public class FunewsDbContext : DbContext
{
    public FunewsDbContext(DbContextOptions<FunewsDbContext> options) : base(options)
    {
    }

    public DbSet<SystemAccount> SystemAccounts => Set<SystemAccount>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
    public DbSet<NewsTag> NewsTags => Set<NewsTag>();
    public DbSet<ArticleApproval> ArticleApprovals => Set<ArticleApproval>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SystemAccount>(e =>
        {
            e.ToTable("SystemAccount");
            e.HasIndex(x => x.AccountEmail).IsUnique();
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Category");
            e.HasOne(x => x.ParentCategory)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentCategoryID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tag>(e =>
        {
            e.ToTable("Tag");
            e.HasIndex(x => x.TagName).IsUnique();
        });

        modelBuilder.Entity<NewsArticle>(e =>
        {
            e.ToTable("NewsArticle");
            e.HasOne(x => x.Category)
                .WithMany(x => x.NewsArticles)
                .HasForeignKey(x => x.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.CreatedBy)
                .WithMany(x => x.CreatedArticles)
                .HasForeignKey(x => x.CreatedByID)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UpdatedBy)
                .WithMany(x => x.UpdatedArticles)
                .HasForeignKey(x => x.UpdatedByID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NewsTag>(e =>
        {
            e.ToTable("NewsTag");
            e.HasKey(x => new { x.NewsArticleID, x.TagID });
            e.HasOne(x => x.NewsArticle)
                .WithMany(x => x.NewsTags)
                .HasForeignKey(x => x.NewsArticleID)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Tag)
                .WithMany(x => x.NewsTags)
                .HasForeignKey(x => x.TagID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ArticleApproval>(e =>
        {
            e.ToTable("ArticleApproval");
            e.HasOne(x => x.NewsArticle)
                .WithMany(x => x.Approvals)
                .HasForeignKey(x => x.NewsArticleID)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ActionBy)
                .WithMany(x => x.Approvals)
                .HasForeignKey(x => x.ActionByID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLog");
            e.HasOne(x => x.Account)
                .WithMany()
                .HasForeignKey(x => x.AccountID)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
