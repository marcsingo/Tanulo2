using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetStudentLessonsWithFilters
{
    public class GetStudentLessonsWithFiltersQueryHandler : IRequestHandler<GetStudentLessonsWithFiltersQueryRequest, List<FilteredStudentLessonDto>>
    {
        private readonly TanuloDBContext _context;

        public GetStudentLessonsWithFiltersQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<FilteredStudentLessonDto>> Handle(GetStudentLessonsWithFiltersQueryRequest request, CancellationToken cancellationToken)
        {
            // Alap lekérdezés a diák azonosítója alapján
            var query = _context.Attendances
                .AsNoTracking()
                .Where(a => a.StudentId == request.StudentId);

            // Dinamikus szűrés az időintervallumra
            if (request.StartDate.HasValue)
            {
                query = query.Where(a => a.Lesson.StartDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(a => a.Lesson.StartDate <= request.EndDate.Value);
            }

            // Dinamikus szűrés a státuszra
            if (request.State.HasValue)
            {
                query = query.Where(a => a.State == request.State.Value);
            }

            // Dinamikus szűrés a fizetési állapotra
            if (request.IsPaid.HasValue)
            {
                query = query.Where(a => a.IsPaid == request.IsPaid.Value);
            }

            return await query
                .OrderBy(a => a.Lesson.StartDate)
                .Select(a => new FilteredStudentLessonDto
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
        }
    }
}