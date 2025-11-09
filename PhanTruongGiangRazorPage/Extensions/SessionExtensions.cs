using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace PhanTruongGiangRazorPages.Extensions // Updated Namespace
{
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        // Helper methods for common session operations
        public static bool IsLoggedIn(this ISession session)
        {
            return !string.IsNullOrEmpty(session.GetString("UserEmail"));
        }

        public static bool IsAdmin(this ISession session)
        {
            return session.GetString("UserRole") == "Admin";
        }

        public static bool IsStaff(this ISession session)
        {
            return session.GetString("UserRole") == "Staff";
        }

        public static int? GetUserId(this ISession session)
        {
            return session.GetInt32("UserId");
        }

        public static string GetUserName(this ISession session)
        {
            return session.GetString("UserName") ?? "Unknown";
        }
    }
}
