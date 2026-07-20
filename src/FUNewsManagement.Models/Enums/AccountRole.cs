namespace FUNewsManagement.Models.Enums;

/// <summary>
/// Role lưu trong SystemAccount. Admin lấy từ appsettings.json (không lưu DB).
/// </summary>
public enum AccountRole
{
    Staff = 1,
    Lecturer = 2,
    Editor = 3
}
