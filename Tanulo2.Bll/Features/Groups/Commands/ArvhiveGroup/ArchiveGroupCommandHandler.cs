using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Groups.Commands.ArchiveGroup
{
    public class ArchiveGroupCommandHandler : IRequestHandler<ArchiveGroupCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public ArchiveGroupCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(ArchiveGroupCommandRequest request, CancellationToken cancellationToken)
        {
            // 1. Dinamikus lekérdezés felépítése
            IQueryable<Group> query = _context.Groups;

            // Csak akkor húzzuk be a memóriába a teljes gráfot, ha rekurzív archiválást kértek
            if (request.IsRecursive)
            {
                query = query
                    .Include(g => g.GroupLessons)
                        .ThenInclude(l => l.Attendances)
                    .Include(g => g.Students)
                        .ThenInclude(s => s.Attendances)
                    .Include(g => g.Students)
                        .ThenInclude(s => s.BillingAccount)
                    .Include(g => g.Students)
                        .ThenInclude(s => s.Relative);
            }

            var group = await query.FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken);

            if (group == null)
            {
                throw new Exception($"A csoport nem található az azonosítóval: {request.GroupId}");
            }

            // 2. Magát a csoportot mindenképpen archiváljuk
            group.IsArchived = true;
            group.LastUpdatedAt = DateTime.UtcNow;

            // 3. Ha rekurzív, jöhet a komplex peremfeltétel-kezelő logika
            if (request.IsRecursive)
            {
                var groupStudentIds = group.Students.Select(s => s.Id).ToHashSet();

                var relativeIds = group.Students.Where(s => s.RelativeId.HasValue).Select(s => s.RelativeId.Value).Distinct().ToList();
                var billingAccountIds = group.Students.Select(s => s.BillingAccountId).Distinct().ToList();

                var outsideStudents = await _context.Students
                    .AsNoTracking()
                    .Where(s => !groupStudentIds.Contains(s.Id))
                    .Where(s => (s.RelativeId.HasValue && relativeIds.Contains(s.RelativeId.Value)) ||
                                billingAccountIds.Contains(s.BillingAccountId))
                    .ToListAsync(cancellationToken);

                var relativesWithOutsideStudents = outsideStudents
                    .Where(s => s.RelativeId.HasValue)
                    .Select(s => s.RelativeId.Value)
                    .ToHashSet();

                var billingAccountsWithOutsideStudents = outsideStudents
                    .Select(s => s.BillingAccountId)
                    .ToHashSet();

                // --- Órák kezelése ---
                foreach (var lesson in group.GroupLessons)
                {
                    bool hasOutsideStudent = lesson.Attendances.Any(a => !groupStudentIds.Contains(a.StudentId));

                    if (!hasOutsideStudent)
                    {
                        lesson.IsArchived = true;
                        lesson.LastUpdatedAt = DateTime.UtcNow;
                    }

                    var groupAttendances = lesson.Attendances.Where(a => groupStudentIds.Contains(a.StudentId));
                    foreach (var attendance in groupAttendances)
                    {
                        attendance.IsArchived = true;
                        attendance.LastUpdatedAt = DateTime.UtcNow;
                    }
                }

                // --- Tanulók és kapcsolt adataik kezelése ---
                foreach (var student in group.Students)
                {
                    student.IsArchived = true;
                    student.LastUpdatedAt = DateTime.UtcNow;

                    foreach (var attendance in student.Attendances)
                    {
                        attendance.IsArchived = true;
                        attendance.LastUpdatedAt = DateTime.UtcNow;
                    }

                    if (student.RelativeId.HasValue && student.Relative != null)
                    {
                        if (!relativesWithOutsideStudents.Contains(student.RelativeId.Value))
                        {
                            student.Relative.IsArchived = true;
                            student.Relative.LastUpdatedAt = DateTime.UtcNow;
                        }
                    }

                    if (student.BillingAccount != null)
                    {
                        if (!billingAccountsWithOutsideStudents.Contains(student.BillingAccountId))
                        {
                            student.BillingAccount.IsArchived = true;
                            student.BillingAccount.LastUpdatedAt = DateTime.UtcNow;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return group.Id;
        }
    }
}