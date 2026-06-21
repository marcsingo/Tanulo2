using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonsByStudentId
{
    public class GetLessonsByStudentIdQueryHandler : IRequestHandler<GetLessonsByStudentIdQueryRequest, List<StudentLessonDto>>
    {
        private readonly TanuloDBContext _context;

        public GetLessonsByStudentIdQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<StudentLessonDto>> Handle(GetLessonsByStudentIdQueryRequest request, CancellationToken cancellationToken)
        {
            var lessons = await _context.Attendances
                .AsNoTracking()
                .Where(a => a.StudentId == request.StudentId)
                .OrderByDescending(a => a.Lesson.StartDate)
                .Select(a => new StudentLessonDto
                {
                    LessonId = a.LessonId,
                    StartDate = a.Lesson.StartDate,
                    Duration = a.Lesson.LessonInfo.Duration,
                    Price = a.CustomPrice ?? a.Lesson.LessonInfo.Price,
                    State = a.State,
                    IsPaid = a.IsPaid,
                    IsGroup = a.Lesson.GroupId.HasValue || a.Lesson.Attendances.Count > 1
                })
                .ToListAsync(cancellationToken);

            return lessons;
        }
    }
}