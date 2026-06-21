using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;
using Microsoft.EntityFrameworkCore;

namespace Tanulo2.Bll.Features.Lessons.Commands.DeleteLessonSeries
{
    public class DeleteLessonSeriesCommandHandler : IRequestHandler<DeleteLessonSeriesCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public DeleteLessonSeriesCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteLessonSeriesCommandRequest request, CancellationToken cancellationToken)
        {
            var baseLesson = await _context.Lessons
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);

            if (baseLesson == null)
            {
                throw new Exception($"A tanóra nem található az azonosítóval: {request.LessonId}");
            }

            // Ha maga a kiinduló óra sem törölhető, azonnal elutasítjuk a kérést
            if (baseLesson.Attendances.Any(a => a.IsPaid || a.State != LessonState.Scheduled))
            {
                throw new Exception("A kiválasztott kiinduló óra már nem tervezett vagy ki van fizetve, így nem törölhető.");
            }

            var lessonsToRemove = new List<Lesson> { baseLesson };

            // Ha a jövőbeli órákat is törölni kell, és az óra része egy sorozatnak
            if (request.Scope == DeleteLessonScope.ThisAndFollowing && baseLesson.LessonSeriesId.HasValue)
            {
                var followingLessons = await _context.Lessons
                    .Include(l => l.Attendances)
                    .Where(l => l.LessonSeriesId == baseLesson.LessonSeriesId && l.StartDate > baseLesson.StartDate)
                    .ToListAsync(cancellationToken);

                foreach (var lesson in followingLessons)
                {
                    // Csak azokat az órákat jelöljük ki törlésre, ahol MINDEN résztvevő még tervezett és kifizetetlen
                    bool canBeDeleted = lesson.Attendances.All(a => !a.IsPaid && a.State == LessonState.Scheduled);

                    if (canBeDeleted)
                    {
                        lessonsToRemove.Add(lesson);
                    }
                }
            }

            _context.Lessons.RemoveRange(lessonsToRemove);

            await _context.SaveChangesAsync(cancellationToken);

            return request.LessonId;
        }
    }
}
