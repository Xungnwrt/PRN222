using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.Models.Entities;

public class Tag
{
    [Key]
    public int TagID { get; set; }

    [Required, MaxLength(50)]
    public string TagName { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Note { get; set; }

    public ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
}
