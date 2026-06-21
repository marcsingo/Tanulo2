using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonsInInterval
{
    public class GetLessonsInIntervalQueryHandler : IRequestHandler<GetLessonsInIntervalQueryRequest, List<LessonLookupDto>>
    {
        private readonly TanuloDBContext _context;

        public GetLessonsInIntervalQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<LessonLookupDto>> Handle(GetLessonsInIntervalQueryRequest request, CancellationToken cancellationToken)
        {
            var lessons = await _context.Lessons
                .AsNoTracking()
                .Where(l => l.StartDate >= request.StartDate && l.StartDate <= request.EndDate)
                .Include(l => l.Attendances)
                    .ThenInclude(a => a.Student)
                .Include(l => l.Group)
                .ToListAsync(cancellationToken);

            return lessons.Select(l => new LessonLookupDto
            {
                Id = l.Id,
                StartDate = l.StartDate,
                EndDate = l.StartDate.AddMinutes(l.LessonInfo.Duration),
                IsGroup = l.GroupId.HasValue || l.Attendances.Count > 1,
                Title = GetLessonTitle(l),
                AttendanceCount = l.Attendances.Count,

                Duration = l.LessonInfo.Duration,
                Price = l.LessonInfo.Price,
                MeetingLink = l.LessonInfo.MeetingLink,
                AbsentMustPay = l.LessonInfo.AbsentMustPay,

                GroupId = l.GroupId,
                GroupName = l.Group?.Name,
                LessonSeriesId = l.LessonSeriesId,
                SentNotificationCount = l.SentNotificationCount,

                Attendances = l.Attendances.Select(a => new LessonAttendanceDetailDto
                {
                    StudentId = a.StudentId,
                    StudentName = $"{a.Student.PersonInfo.LastName} {a.Student.PersonInfo.FirstName}",
                    State = a.State,
                    IsPaid = a.IsPaid,
                    CustomPrice = a.CustomPrice
                }).ToList()
            }).ToList();
        }

        private static string GetLessonTitle(Lesson l)
        {
            if (l.GroupId.HasValue)
                return l.Group?.Name ?? "Csoportos óra";

            if (l.Attendances.Count == 1)
            {
                var student = l.Attendances.First().Student;
                return $"{student.PersonInfo.LastName} {student.PersonInfo.FirstName}";
            }

            return l.Attendances.Count > 1 ? "Ad-hoc csoport" : "Üres óra";
        }
    }
}
