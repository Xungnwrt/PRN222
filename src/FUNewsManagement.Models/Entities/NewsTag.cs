using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Models.Entities;

public class NewsTag
{
    [MaxLength(20)]
    public string NewsArticleID { get; set; } = string.Empty;

    public int TagID { get; set; }

    [ForeignKey(nameof(NewsArticleID))]
    public NewsArticle? NewsArticle { get; set; }

    [ForeignKey(nameof(TagID))]
    public Tag? Tag { get; set; }
}
