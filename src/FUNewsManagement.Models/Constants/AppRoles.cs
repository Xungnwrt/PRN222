namespace FUNewsManagement.Models.Constants;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Lecturer = "Lecturer";
    public const string Editor = "Editor";

    public static string FromAccountRole(int accountRole) => accountRole switch
    {
        1 => Staff,
        2 => Lecturer,
        3 => Editor,
        _ => "Unknown"
    };

    public static int? ToAccountRole(string roleName) => roleName switch
    {
        Staff => 1,
        Lecturer => 2,
        Editor => 3,
        _ => null
    };
}
