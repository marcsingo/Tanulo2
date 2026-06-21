using System.Security.Claims;

namespace Tanulo2.ApiService.Infrastructure
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("sub");
            return int.Parse(value ?? throw new InvalidOperationException("Felhasználó ID nem található a tokenben."));
        }

        public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");
        public static bool IsStudent(this ClaimsPrincipal user) => user.IsInRole("Student");
        public static bool IsRelative(this ClaimsPrincipal user) => user.IsInRole("Relative");
    }
}
