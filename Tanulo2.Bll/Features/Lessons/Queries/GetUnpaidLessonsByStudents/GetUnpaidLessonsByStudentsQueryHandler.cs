using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByStudents
{
    public class GetUnpaidLessonsByStudentsQueryHandler
        : IRequestHandler<GetUnpaidLessonsByStudentsQueryRequest, List<StudentUnpaidLessonsDto>>
    {
        private readonly TanuloDBContext _context;

        public GetUnpaidLessonsByStudentsQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<StudentUnpaidLessonsDto>> Handle(
            GetUnpaidLessonsByStudentsQueryRequest request,
            CancellationToken cancellationToken)
        {
            bool filterByMonth = request.Year.HasValue && request.Month.HasValue;

            return await _context.Students
                .AsNoTracking()
                .Where(s => !s.IsArchived && s.RelativeId == null && s.Attendances.Any(a =>
                    !a.IsPaid &&
                    (a.State == LessonState.Completed || (a.State == LessonState.Absent && s.LessonInfo.AbsentMustPay)) &&
                    (!filterByMonth || (a.Lesson.StartDate.Year == request.Year && a.Lesson.StartDate.Month == request.Month))))
                .OrderBy(s => s.PersonInfo.LastName)
                .ThenBy(s => s.PersonInfo.FirstName)
                .Select(s => new StudentUnpaidLessonsDto
                {
                    StudentId = s.Id,
                    StudentName = s.PersonInfo.FirstName + " " + s.PersonInfo.LastName,
                    Lessons = s.Attendances
                        .Where(a =>
                            !a.IsPaid &&
                            (a.State == LessonState.Completed || (a.State == LessonState.Absent && s.LessonInfo.AbsentMustPay)) &&
                            (!filterByMonth || (a.Lesson.StartDate.Year == request.Year && a.Lesson.StartDate.Month == request.Month)))
                        .OrderBy(a => a.Lesson.StartDate)
                        .Select(a => new UnpaidLessonDto
                        {
                            LessonId = a.LessonId,
                            StartDate = a.Lesson.StartDate,
                            Price = a.CustomPrice ?? a.Lesson.LessonInfo.Price,
                            State = a.State
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
