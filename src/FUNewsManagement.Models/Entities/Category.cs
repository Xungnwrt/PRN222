using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Models.Entities;

public class Category
{
    [Key]
    public short CategoryID { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Giữ tên cột theo DB Assign gốc (CategoryDesciption).</summary>
    [Required, MaxLength(250)]
    [Column("CategoryDesciption")]
    public string CategoryDescription { get; set; } = string.Empty;

    public short? ParentCategoryID { get; set; }

    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(ParentCategoryID))]
    public Category? ParentCategory { get; set; }

    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
}
