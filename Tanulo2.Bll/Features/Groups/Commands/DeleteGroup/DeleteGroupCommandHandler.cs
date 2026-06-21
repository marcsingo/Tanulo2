using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Groups.Commands.DeleteGroup
{
    public class DeleteGroupCommandHandler : IRequestHandler<DeleteGroupCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public DeleteGroupCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteGroupCommandRequest request, CancellationToken cancellationToken)
        {
            // 1. Dinamikus lekérdezés
            IQueryable<Group> query = _context.Groups.IgnoreQueryFilters();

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

            // --- FŐ VÉDVONAL ---
            // Feltételezzük, hogy a BaseEntity tartalmazza az IsArchived mezőt
            if (!group.IsArchived)
            {
                throw new Exception("Fizikailag csak olyan csoportot lehet törölni, ami már archiválva lett!");
            }

            if (request.IsRecursive)
            {
                var groupStudentIds = group.Students.Select(s => s.Id).ToHashSet();

                // Erőforrás-hivatkozások feltérképezése a csoporton KÍVÜL
                var relativeIds = group.Students.Where(s => s.RelativeId.HasValue).Select(s => s.RelativeId.Value).Distinct().ToList();
                var billingAccountIds = group.Students.Select(s => s.BillingAccountId).Distinct().ToList();

                var outsideStudents = await _context.Students
                    .IgnoreQueryFilters()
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

                // --- Órák fizikai törlése ---
                foreach (var lesson in group.GroupLessons.ToList())
                {
                    bool hasOutsideStudent = lesson.Attendances.Any(a => !groupStudentIds.Contains(a.StudentId));

                    // A jelenléti ívek (Attendance) fizikai törlése, ha archiválva vannak
                    var groupAttendances = lesson.Attendances.Where(a => groupStudentIds.Contains(a.StudentId)).ToList();
                    foreach (var attendance in groupAttendances)
                    {
                        if (attendance.IsArchived)
                        {
                            _context.Remove(attendance);
                        }
                    }

                    // A tanóra törlése: csak ha archivált, és nincs rajta külsős diák
                    if (!hasOutsideStudent && lesson.IsArchived)
                    {
                        _context.Remove(lesson);
                    }
                }

                // --- Tanulók és kapcsolt adataik fizikai törlése ---
                foreach (var student in group.Students.ToList())
                {
                    // A diák egyéni jelenléteinek törlése
                    foreach (var attendance in student.Attendances.ToList())
                    {
                        if (attendance.IsArchived)
                        {
                            _context.Remove(attendance);
                        }
                    }

                    // Hozzátartozó törlése: archivált ÉS nincs külső hivatkozása
                    if (student.RelativeId.HasValue && student.Relative != null)
                    {
                        if (!relativesWithOutsideStudents.Contains(student.RelativeId.Value) && student.Relative.IsArchived)
                        {
                            _context.Remove(student.Relative);
                        }
                    }

                    // Számla törlése: archivált ÉS nincs külső hivatkozása
                    if (student.BillingAccount != null)
                    {
                        if (!billingAccountsWithOutsideStudents.Contains(student.BillingAccountId) && student.BillingAccount.IsArchived)
                        {
                            _context.Remove(student.BillingAccount);
                        }
                    }

                    // Végül maga a diák törlése
                    if (student.IsArchived)
                    {
                        _context.Remove(student);
                    }
                }
            }

            // Magát a csoportot fizikailag is eltávolítjuk
            _context.Remove(group);

            await _context.SaveChangesAsync(cancellationToken);

            return group.Id;
        }
    }
}