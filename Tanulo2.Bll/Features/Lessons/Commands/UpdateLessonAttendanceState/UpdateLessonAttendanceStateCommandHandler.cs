using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateAttendanceState
{
    public class UpdateAttendanceStateCommandHandler : IRequestHandler<UpdateAttendanceStateCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public UpdateAttendanceStateCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateAttendanceStateCommandRequest request, CancellationToken cancellationToken)
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.LessonId == request.LessonId && a.StudentId == request.StudentId, cancellationToken);

            if (attendance == null)
            {
                throw new Exception($"Nem található jelenléti ív a megadott diákhoz (ID: {request.StudentId}) és tanórához (ID: {request.LessonId}).");
            }

            // Pénzügyi védvonal: kifizetett órát nem állítunk vissza tervezettre
            if (attendance.IsPaid && request.State == LessonState.Scheduled)
            {
                throw new Exception("Ezt az órát már kifizették, így nem lehet visszaállítani 'Tervezett' (Scheduled) állapotba!");
            }

            attendance.State = request.State;
            attendance.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return attendance.LessonId;
        }
    }
}