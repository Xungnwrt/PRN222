using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email bắt buộc")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu bắt buộc")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
