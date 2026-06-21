using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.BulkUpdateLessonsState
{
    public class BulkUpdateLessonsStateCommandHandler : IRequestHandler<BulkUpdateLessonsStateCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public BulkUpdateLessonsStateCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(BulkUpdateLessonsStateCommandRequest request, CancellationToken cancellationToken)
        {
            if (request.LessonIds == null || !request.LessonIds.Any())
            {
                return 0;
            }

            var attendances = await _context.Attendances
                .Where(a => request.LessonIds.Contains(a.LessonId))
                .ToListAsync(cancellationToken);

            if (!attendances.Any())
            {
                throw new Exception("A megadott azonosítókkal nem találhatóak jelenléti ívek.");
            }

            var paidAttendances = attendances.Where(a => a.IsPaid).ToList();
            if (paidAttendances.Any() && request.State == LessonState.Scheduled)
            {
                throw new Exception("Egy vagy több kijelölt órának már van kifizetett jelenléte, így nem állíthatóak vissza 'Tervezett' (Scheduled) állapotba!");
            }

            int updatedCount = 0;

            foreach (var attendance in attendances)
            {
                if (attendance.State != request.State)
                {
                    attendance.State = request.State;
                    attendance.LastUpdatedAt = DateTime.UtcNow;
                    updatedCount++;
                }
            }

            if (updatedCount > 0)
            {
                await _context.SaveChangesAsync(cancellationToken);
            }

            // Visszaadjuk az érintett egyedi tanórák számát
            return attendances.Select(a => a.LessonId).Distinct().Count();
        }
    }
}