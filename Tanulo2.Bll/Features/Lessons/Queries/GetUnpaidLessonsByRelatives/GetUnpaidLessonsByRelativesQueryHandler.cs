using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetUnpaidLessonsByRelatives
{
    public class GetUnpaidLessonsByRelativesQueryHandler
        : IRequestHandler<GetUnpaidLessonsByRelativesQueryRequest, List<RelativeUnpaidLessonsDto>>
    {
        private readonly TanuloDBContext _context;

        public GetUnpaidLessonsByRelativesQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<RelativeUnpaidLessonsDto>> Handle(
            GetUnpaidLessonsByRelativesQueryRequest request,
            CancellationToken cancellationToken)
        {
            bool filterByMonth = request.Year.HasValue && request.Month.HasValue;

            return await _context.Relatives
                .AsNoTracking()
                .Where(r => !r.IsArchived && r.Students.Any(s =>
                    !s.IsArchived && s.Attendances.Any(a =>
                        !a.IsPaid &&
                        (a.State == LessonState.Completed || (a.State == LessonState.Absent && s.LessonInfo.AbsentMustPay)) &&
                        (!filterByMonth || (a.Lesson.StartDate.Year == request.Year && a.Lesson.StartDate.Month == request.Month)))))
                .OrderBy(r => r.PersonInfo.LastName)
                .ThenBy(r => r.PersonInfo.FirstName)
                .Select(r => new RelativeUnpaidLessonsDto
                {
                    RelativeId = r.Id,
                    RelativeName = r.PersonInfo.FirstName + " " + r.PersonInfo.LastName,
                    Students = r.Students
                        .Where(s => !s.IsArchived && s.Attendances.Any(a =>
                            !a.IsPaid &&
                            (a.State == LessonState.Completed || (a.State == LessonState.Absent && s.LessonInfo.AbsentMustPay)) &&
                            (!filterByMonth || (a.Lesson.StartDate.Year == request.Year && a.Lesson.StartDate.Month == request.Month))))
                        .OrderBy(s => s.PersonInfo.LastName)
                        .ThenBy(s => s.PersonInfo.FirstName)
                        .Select(s => new StudentUnpaidSummaryDto
                        {
                            StudentId = s.Id,
                            StudentName = s.PersonInfo.FirstName + " " + s.PersonInfo.LastName,
                            Lessons = s.Attendances
                                .Where(a =>
                                    !a.IsPaid &&
                                    (a.State == LessonState.Completed || (a.State == LessonState.Absent && s.LessonInfo.AbsentMustPay)) &&
                                    (!filterByMonth || (a.Lesson.StartDate.Year == request.Year && a.Lesson.StartDate.Month == request.Month)))
                                .OrderBy(a => a.Lesson.StartDate)
                                .Select(a => new RelativeUnpaidLessonDto
                                {
                                    LessonId = a.LessonId,
                                    StartDate = a.Lesson.StartDate,
                                    Price = a.CustomPrice ?? a.Lesson.LessonInfo.Price,
                                    State = a.State
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
