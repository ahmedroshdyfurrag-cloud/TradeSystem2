using System;

namespace TradeSystem2
{
    /// <summary>
    /// Static class to manage user session information
    /// Stores current logged-in user details accessible throughout the application
    /// </summary>
    public static class UserSession
    {
        /// <summary>
        /// Gets or sets the current user's ID
        /// </summary>
        public static int UserID { get; set; }

        /// <summary>
        /// Gets or sets the current user's username
        /// </summary>
        public static string UserName { get; set; }

        /// <summary>
        /// Gets or sets the current user's full name
        /// </summary>
        public static string FullName { get; set; }

        /// <summary>
        /// Gets or sets the current user's role (Admin, User, Manager, etc.)
        /// </summary>
        public static string Role { get; set; }

        /// <summary>
        /// Gets or sets the login time
        /// </summary>
        public static DateTime LoginTime { get; set; }

        /// <summary>
        /// Gets or sets additional user data (optional)
        /// </summary>
        public static string Email { get; set; }

        /// <summary>
        /// Gets or sets the user's department (optional)
        /// </summary>
        public static string Department { get; set; }

        /// <summary>
        /// Gets or sets whether the user is an administrator
        /// </summary>
        public static bool IsAdmin
        {
            get { return Role != null && Role.Equals("Admin", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Gets or sets whether the user is a manager
        /// </summary>
        public static bool IsManager
        {
            get { return Role != null && Role.Equals("Manager", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Gets the session duration
        /// </summary>
        public static TimeSpan SessionDuration
        {
            get { return DateTime.Now - LoginTime; }
        }

        /// <summary>
        /// Checks if a user is currently logged in
        /// </summary>
        public static bool IsLoggedIn
        {
            get { return UserID > 0 && !string.IsNullOrEmpty(UserName); }
        }

        /// <summary>
        /// Clears all session data (used when logging out)
        /// </summary>
        public static void Clear()
        {
            UserID = 0;
            UserName = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
            Email = string.Empty;
            Department = string.Empty;
            LoginTime = DateTime.MinValue;
        }

        /// <summary>
        /// Gets a welcome message for the current user
        /// </summary>
        public static string GetWelcomeMessage()
        {
            if (!IsLoggedIn)
                return "مرحباً";

            string greeting = GetTimeBasedGreeting();
            return $"{greeting} {FullName}";
        }

        /// <summary>
        /// Gets a time-based greeting in Arabic
        /// </summary>
        private static string GetTimeBasedGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 5 && hour < 12)
                return "صباح الخير";
            else if (hour >= 12 && hour < 17)
                return "مساء الخير";
            else if (hour >= 17 && hour < 21)
                return "مساء الخير";
            else
                return "مساء الخير";
        }

        /// <summary>
        /// Checks if the current user has a specific permission
        /// </summary>
        /// <param name="permission">The permission to check (e.g., "CanAddUsers", "CanDeleteInvoices")</param>
        /// <returns>True if user has permission, false otherwise</returns>
        public static bool HasPermission(string permission)
        {
            // Admins have all permissions
            if (IsAdmin)
                return true;

            // Add your permission logic here
            // This is a placeholder - you should implement this based on your database structure
            // Example: Query database for user permissions

            return false;
        }

        /// <summary>
        /// Gets user display name for UI
        /// </summary>
        public static string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(FullName))
                    return FullName;
                else if (!string.IsNullOrEmpty(UserName))
                    return UserName;
                else
                    return "مستخدم";
            }
        }

        /// <summary>
        /// Gets formatted session info for logging
        /// </summary>
        public static string GetSessionInfo()
        {
            return $"User: {UserName} ({FullName}), Role: {Role}, Login Time: {LoginTime:yyyy-MM-dd HH:mm:ss}";
        }
    }
}
