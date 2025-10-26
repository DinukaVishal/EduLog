using EduLog.Models;

namespace EduLog.Security
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static string? GetUserCode() => CurrentUser?.Code;

        public static string? GetRole() => CurrentUser?.Role;

        public static string? GetFullName() => CurrentUser?.FullName;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
