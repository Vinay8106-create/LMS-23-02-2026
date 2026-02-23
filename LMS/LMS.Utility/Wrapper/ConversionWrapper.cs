using Galaxy.Domain.Models;

namespace LMS.Utility
{
    public static class ConversionWrapper
    {
        public static string GetFullName(User? user) =>
           user == null ? string.Empty : string.Join(" ", new[] { user.FirstName, user.MiddleName, user.LastName }
           .Where(s => !string.IsNullOrEmpty(s)));
    }
}
