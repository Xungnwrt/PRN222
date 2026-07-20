using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.Models.Entities;

public class SystemAccount
{
    [Key]
    public short AccountID { get; set; }

    [Required, MaxLength(100)]
    public string AccountName { get; set; } = string.Empty;

    [Required, MaxLength(70), EmailAddress]
    public string AccountEmail { get; set; } = string.Empty;

    /// <summary>1=Staff, 2=Lecturer, 3=Editor</summary>
    public int AccountRole { get; set; }

    [Required, MaxLength(70)]
    public string AccountPassword { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ICollection<NewsArticle> CreatedArticles { get; set; } = new List<NewsArticle>();
    public ICollection<NewsArticle> UpdatedArticles { get; set; } = new List<NewsArticle>();
    public ICollection<ArticleApproval> Approvals { get; set; } = new List<ArticleApproval>();
}
