using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Models.Entities;

public class NewsArticle
{
    [Key]
    [MaxLength(20)]
    public string NewsArticleID { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? NewsTitle { get; set; }

    [Required, MaxLength(150)]
    public string Headline { get; set; } = string.Empty;

    public DateTime? CreatedDate { get; set; }

    [MaxLength(4000)]
    public string? NewsContent { get; set; }

    [MaxLength(400)]
    public string? NewsSource { get; set; }

    public short? CategoryID { get; set; }

    /// <summary>1 = active/public-ready, 0 = inactive</summary>
    public bool? NewsStatus { get; set; }

    /// <summary>0=Draft, 1=Pending, 2=Approved, 3=Rejected, 4=Published</summary>
    public byte WorkflowStatus { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public short? CreatedByID { get; set; }
    public short? UpdatedByID { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? PublishedDate { get; set; }

    [ForeignKey(nameof(CategoryID))]
    public Category? Category { get; set; }

    [ForeignKey(nameof(CreatedByID))]
    public SystemAccount? CreatedBy { get; set; }

    [ForeignKey(nameof(UpdatedByID))]
    public SystemAccount? UpdatedBy { get; set; }

    public ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    public ICollection<ArticleApproval> Approvals { get; set; } = new List<ArticleApproval>();
}
