using System.ComponentModel.DataAnnotations;
using FUNewsManagement.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FUNewsManagement.Web.ViewModels;

public class NewsListViewModel
{
    public string? Keyword { get; set; }
    public short? CategoryId { get; set; }
    public byte? WorkflowStatus { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int Total { get; set; }
    public List<NewsArticle> Items { get; set; } = new();
    public SelectList? Categories { get; set; }

    public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling(Total / (double)PageSize);
}

public class NewsFormViewModel
{
    public string? NewsArticleID { get; set; }

    [MaxLength(400)]
    [Display(Name = "Tiêu đề")]
    public string? NewsTitle { get; set; }

    [Required, MaxLength(150)]
    [Display(Name = "Headline")]
    public string Headline { get; set; } = string.Empty;

    [MaxLength(4000)]
    [Display(Name = "Nội dung")]
    public string? NewsContent { get; set; }

    [MaxLength(400)]
    [Display(Name = "Nguồn")]
    public string? NewsSource { get; set; }

    [Required]
    [Display(Name = "Category")]
    public short? CategoryID { get; set; }

    [Display(Name = "Tags")]
    public List<int> SelectedTagIds { get; set; } = new();

    public byte WorkflowStatus { get; set; }
    public string? RejectionReason { get; set; }
    public bool IsEdit { get; set; }

    public SelectList? Categories { get; set; }
    public MultiSelectList? Tags { get; set; }
}

public class RejectViewModel
{
    public string NewsArticleID { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lý do từ chối bắt buộc")]
    [MaxLength(500)]
    [Display(Name = "Lý do từ chối")]
    public string Reason { get; set; } = string.Empty;
}

public class CategoryFormViewModel
{
    public short CategoryID { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    [Display(Name = "Mô tả")]
    public string CategoryDescription { get; set; } = string.Empty;

    public short? ParentCategoryID { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsEdit { get; set; }
    public SelectList? Parents { get; set; }
}

public class TagFormViewModel
{
    public int TagID { get; set; }

    [Required, MaxLength(50)]
    public string TagName { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Note { get; set; }

    public bool IsEdit { get; set; }
}

public class DashboardViewModel
{
    public Dictionary<byte, int> WorkflowSummary { get; set; } = new();
    public Dictionary<string, int> CategorySummary { get; set; } = new();
    public int TotalArticles { get; set; }
    public int PublishedCount { get; set; }
    public int PendingCount { get; set; }
}
