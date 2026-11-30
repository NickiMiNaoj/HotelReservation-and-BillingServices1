using System;

namespace Model
{
    /// <summary>
    /// Central C# session holder for the currently authenticated staff member.
    /// Cleared on logout and checked by controllers for role-based access control.
    /// </summary>
    public static class UserSession
    {
        public static Employee? CurrentUser { get; private set; }

        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        public static bool IsFrontDesk => CurrentUser != null && CurrentUser.Role.Equals("Front Desk", StringComparison.OrdinalIgnoreCase);

        public static int CurrentEmployeeId => CurrentUser?.EmployeeID ?? 0;
        public static string CurrentFullName => CurrentUser?.FullName ?? string.Empty;
        public static string CurrentRole => CurrentUser?.Role ?? string.Empty;
        public static string CurrentUsername => CurrentUser?.Username ?? string.Empty;

        public static void SetUser(Employee employee)
        {
            CurrentUser = employee ?? throw new ArgumentNullException(nameof(employee));
        }

        public static void Clear()
        {
            CurrentUser = null;
        }

        public static void RequireAuthenticated()
        {
            if (CurrentUser == null)
                throw new UnauthorizedAccessException("Authentication is required. Please log in first.");
        }

        public static void RequireRole(params string[] allowedRoles)
        {
            RequireAuthenticated();
            foreach (string role in allowedRoles)
            {
                if (CurrentUser!.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            throw new UnauthorizedAccessException($"Access Denied: This action is restricted to {string.Join(" or ", allowedRoles)}.");
        }
    }
}
