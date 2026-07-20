using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.Web.ViewModels;

public class AccountFormViewModel
{
    public short AccountID { get; set; }

    [Required, MaxLength(100)]
    [Display(Name = "Họ tên")]
    public string AccountName { get; set; } = string.Empty;

    [Required, MaxLength(70), EmailAddress]
    [Display(Name = "Email")]
    public string AccountEmail { get; set; } = string.Empty;

    [Display(Name = "Vai trò")]
    public int AccountRole { get; set; } = 1;

    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string? AccountPassword { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    public bool IsEdit { get; set; }
}
