using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;
using Microsoft.EntityFrameworkCore;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateLesson
{
    public class UpdateLessonCommandHandler : IRequestHandler<UpdateLessonCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public UpdateLessonCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateLessonCommandRequest request, CancellationToken cancellationToken)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);

            if (lesson == null)
            {
                throw new Exception($"A tanóra nem található az azonosítóval: {request.LessonId}");
            }

            bool isAnyDataChanged = false;

            if (request.StartDate.HasValue)
            {
                lesson.StartDate = request.StartDate.Value;
                isAnyDataChanged = true;
            }

            if (request.Duration.HasValue)
            {
                lesson.LessonInfo.Duration = request.Duration.Value;
                isAnyDataChanged = true;
            }

            if (request.Price.HasValue)
            {
                lesson.LessonInfo.Price = request.Price.Value;
                isAnyDataChanged = true;
            }

            if (request.MeetingLink != null)
            {
                lesson.LessonInfo.MeetingLink = request.MeetingLink;
                isAnyDataChanged = true;
            }

            if (request.AbsentMustPay.HasValue)
            {
                lesson.LessonInfo.AbsentMustPay = request.AbsentMustPay.Value;
                isAnyDataChanged = true;
            }

            if (request.State.HasValue)
            {
                foreach (var attendance in lesson.Attendances)
                {
                    attendance.State = request.State.Value;
                }
                isAnyDataChanged = true;
            }

            if (isAnyDataChanged)
            {
                lesson.LastUpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return lesson.Id;
        }
    }
}
