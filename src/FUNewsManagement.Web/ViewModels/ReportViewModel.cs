using System.ComponentModel.DataAnnotations;
using FUNewsManagement.Models.Entities;

namespace FUNewsManagement.Web.ViewModels;

public class ReportViewModel
{
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Từ ngày")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(-30);

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Đến ngày")]
    public DateTime EndDate { get; set; } = DateTime.Today;

    public List<NewsArticle> Articles { get; set; } = new();
    public Dictionary<byte, int> WorkflowSummary { get; set; } = new();
    public bool HasSearched { get; set; }
}
