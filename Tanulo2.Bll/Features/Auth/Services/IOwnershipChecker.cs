using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Auth.Services
{
    public interface IOwnershipChecker
    {
        Task<bool> CanAccessStudentAsync(ClaimsPrincipal user, int studentId, CancellationToken ct = default);
        Task<bool> CanAccessRelativeAsync(ClaimsPrincipal user, int relativeId, CancellationToken ct = default);
        Task<bool> CanAccessBillingAccountAsync(ClaimsPrincipal user, int billingAccountId, CancellationToken ct = default);
    }

    public class OwnershipChecker : IOwnershipChecker
    {
        private readonly TanuloDBContext _context;

        public OwnershipChecker(TanuloDBContext context)
        {
            _context = context;
        }

        public Task<bool> CanAccessStudentAsync(ClaimsPrincipal user, int studentId, CancellationToken ct = default)
        {
            if (user.IsInRole("Admin")) return Task.FromResult(true);

            var userId = GetUserId(user);

            if (user.IsInRole("Student"))
                return Task.FromResult(userId == studentId);

            if (user.IsInRole("Relative"))
                return _context.Students.AnyAsync(s => s.Id == studentId && s.RelativeId == userId, ct);

            return Task.FromResult(false);
        }

        public Task<bool> CanAccessRelativeAsync(ClaimsPrincipal user, int relativeId, CancellationToken ct = default)
        {
            if (user.IsInRole("Admin")) return Task.FromResult(true);

            var userId = GetUserId(user);

            if (user.IsInRole("Relative"))
                return Task.FromResult(userId == relativeId);

            return Task.FromResult(false);
        }

        public async Task<bool> CanAccessBillingAccountAsync(ClaimsPrincipal user, int billingAccountId, CancellationToken ct = default)
        {
            if (user.IsInRole("Admin")) return true;

            var userId = GetUserId(user);

            if (user.IsInRole("Student"))
                return await _context.Students.AnyAsync(s => s.Id == userId && s.BillingAccountId == billingAccountId, ct);

            if (user.IsInRole("Relative"))
                return await _context.Relatives.AnyAsync(r => r.Id == userId && r.BillingAccountId == billingAccountId, ct);

            return false;
        }

        private static int GetUserId(ClaimsPrincipal user)
        {
            var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("sub")?.Value;
            return int.Parse(value ?? throw new InvalidOperationException("Felhasználó ID nem található a tokenben."));
        }
    }
}
