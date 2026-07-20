using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Models.Entities;

public class ArticleApproval
{
    [Key]
    public int ApprovalID { get; set; }

    [Required, MaxLength(20)]
    public string NewsArticleID { get; set; } = string.Empty;

    /// <summary>1=Submit, 2=Approve, 3=Reject, 4=Publish, 5=Unpublish</summary>
    public byte ActionType { get; set; }

    public short ActionByID { get; set; }

    public DateTime ActionDate { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Comments { get; set; }

    public byte? FromStatus { get; set; }
    public byte? ToStatus { get; set; }

    [ForeignKey(nameof(NewsArticleID))]
    public NewsArticle? NewsArticle { get; set; }

    [ForeignKey(nameof(ActionByID))]
    public SystemAccount? ActionBy { get; set; }
}
