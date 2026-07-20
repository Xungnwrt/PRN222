using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.Web.ViewModels;

public class ProfileViewModel
{
    public short AccountID { get; set; }

    [Required, MaxLength(100)]
    [Display(Name = "Họ tên")]
    public string AccountName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string AccountEmail { get; set; } = string.Empty;

    [Display(Name = "Vai trò")]
    public string RoleName { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu mới (để trống nếu không đổi)")]
    public string? NewPassword { get; set; }
}
