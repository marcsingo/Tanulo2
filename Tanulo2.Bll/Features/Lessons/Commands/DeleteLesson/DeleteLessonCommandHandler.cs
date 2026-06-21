using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;
using Microsoft.EntityFrameworkCore;

namespace Tanulo2.Bll.Features.Lessons.Commands.DeleteLesson
{
    public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public DeleteLessonCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteLessonCommandRequest request, CancellationToken cancellationToken)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);

            if (lesson == null)
            {
                throw new Exception($"A tanóra nem található az azonosítóval: {request.LessonId}");
            }

            // Szigorított Védvonal: Ha BÁRMELYIK résztvevő órája már ki van fizetve, 
            // VAGY az állapota már nem 'Scheduled' (tehát megtartották, hiányzott, stb.), blokkoljuk a törlést!
            if (lesson.Attendances.Any(a => a.IsPaid || a.State != LessonState.Scheduled))
            {
                throw new Exception("Csak tervezett (Scheduled) és ki nem fizetett órákat lehet törölni!");
            }

            _context.Lessons.Remove(lesson);

            await _context.SaveChangesAsync(cancellationToken);

            return request.LessonId;
        }
    }
}
