// Global session data holder for authentication
public static class SessionData
{
    public static string UserEmail { get; set; } = "";
    public static string UserRole { get; set; } = "";
    public static string? OfficeName { get; set; } = "";
    public static int? OfficeID { get; set; }
    public static int UserID { get; set; }
    public static int UserId { get; set; }
    public static string UserFullName { get; set; } = "";
    public static int UserNameId { get; set; }
    public static int UserOfficeId { get; set; }
    public static bool IsLoggedIn { get; set; } = false;
}
