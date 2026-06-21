using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.RegisterLessonSeries
{
    public class RegisterLessonSeriesCommandHandler : IRequestHandler<RegisterLessonSeriesCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public RegisterLessonSeriesCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterLessonSeriesCommandRequest request, CancellationToken cancellationToken)
        {
            bool hasStudents = request.StudentIds != null && request.StudentIds.Any();
            bool hasGroup = request.GroupId.HasValue;

            if (!hasStudents && !hasGroup)
            {
                throw new Exception("Meg kell adni legalább egy diákot vagy egy csoportot.");
            }
            if (hasStudents && hasGroup)
            {
                throw new Exception("Nem adhatsz meg egyszerre diáklistát és csoportot is.");
            }
            if (!request.SeriesCount.HasValue && !request.EndDate.HasValue)
            {
                throw new Exception("Meg kell adni a SeriesCount vagy az EndDate egyikét.");
            }
            if (request.SeriesCount.HasValue && request.EndDate.HasValue)
            {
                throw new Exception("Csak a SeriesCount vagy az EndDate adható meg, a kettő együtt nem.");
            }

            LessonInfo? defaultLessonInfo = null;
            var studentIdsForAttendance = new List<int>();

            if (hasGroup)
            {
                var group = await _context.Groups
                    .Include(g => g.Students)
                    .FirstOrDefaultAsync(g => g.Id == request.GroupId.Value, cancellationToken);

                if (group == null)
                {
                    throw new Exception("A megadott csoport nem található.");
                }

                defaultLessonInfo = group.LessonInfo;
                studentIdsForAttendance = group.Students.Select(s => s.Id).ToList();
            }
            else
            {
                var students = await _context.Students
                    .Where(s => request.StudentIds!.Contains(s.Id))
                    .ToListAsync(cancellationToken);

                if (students.Count != request.StudentIds!.Count)
                {
                    throw new Exception("Egy vagy több megadott diák nem található az adatbázisban.");
                }

                if (students.Count == 1)
                {
                    defaultLessonInfo = students.First().LessonInfo;
                }

                studentIdsForAttendance = students.Select(s => s.Id).ToList();
            }

            var baseLessonInfo = new LessonInfo
            {
                Duration = request.Duration ?? defaultLessonInfo?.Duration ?? 60,
                Price = request.Price ?? defaultLessonInfo?.Price ?? 0,
                MeetingLink = request.MeetingLink ?? defaultLessonInfo?.MeetingLink ?? "",
                AbsentMustPay = request.AbsentMustPay ?? defaultLessonInfo?.AbsentMustPay ?? false
            };

            DateTime currentDate = request.StartDate.Date;
            while (currentDate.DayOfWeek != request.DayOfWeek)
            {
                currentDate = currentDate.AddDays(1);
            }
            currentDate = currentDate.Add(request.StartTime);

            var lessonSeries = new LessonSeries
            {
                DayOfWeek = request.DayOfWeek,
                StartTime = request.StartTime,
                DurationInMinutes = baseLessonInfo.Duration,
                StartDate = request.StartDate,
                EndDate = request.EndDate ?? currentDate.AddDays((request.SeriesCount!.Value - 1) * 7)
            };

            int generatedCount = 0;
            var lessonsToCreate = new List<Lesson>();

            while (true)
            {
                if (request.EndDate.HasValue && currentDate > request.EndDate.Value)
                {
                    break;
                }
                if (request.SeriesCount.HasValue && generatedCount >= request.SeriesCount.Value)
                {
                    break;
                }

                var attendances = studentIdsForAttendance.Select(id => new Attendance
                {
                    StudentId = id,
                    State = LessonState.Scheduled
                }).ToList();

                var lesson = new Lesson
                {
                    StartDate = currentDate,
                    LessonInfo = new LessonInfo
                    {
                        Duration = baseLessonInfo.Duration,
                        Price = baseLessonInfo.Price,
                        MeetingLink = baseLessonInfo.MeetingLink,
                        AbsentMustPay = baseLessonInfo.AbsentMustPay
                    },
                    GroupId = request.GroupId,
                    LessonSeries = lessonSeries,
                    Attendances = attendances
                };

                lessonsToCreate.Add(lesson);

                currentDate = currentDate.AddDays(7);
                generatedCount++;
            }

            _context.LessonSeries.Add(lessonSeries);
            _context.Lessons.AddRange(lessonsToCreate);

            await _context.SaveChangesAsync(cancellationToken);

            return lessonSeries.Id;
        }
    }
}