using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;
using Microsoft.EntityFrameworkCore;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateLessonSeries
{
    public class UpdateLessonSeriesCommandHandler : IRequestHandler<UpdateLessonSeriesCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public UpdateLessonSeriesCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateLessonSeriesCommandRequest request, CancellationToken cancellationToken)
        {
            var baseLesson = await _context.Lessons
                .Include(l => l.LessonSeries)
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == request.LessonId, cancellationToken);

            if (baseLesson == null)
            {
                throw new Exception($"A tanóra nem található az azonosítóval: {request.LessonId}");
            }

            if (baseLesson.LessonSeriesId == null || baseLesson.LessonSeries == null)
            {
                throw new Exception("Ez a tanóra nem része egy ismétlődő sorozatnak.");
            }

            if (request.NewSeriesCount.HasValue && request.NewEndDate.HasValue)
            {
                throw new Exception("Csak a NewSeriesCount vagy a NewEndDate adható meg, a kettő együtt nem.");
            }

            var allSeriesLessons = await _context.Lessons
                .Include(l => l.Attendances)
                .Where(l => l.LessonSeriesId == baseLesson.LessonSeriesId)
                .OrderBy(l => l.StartDate)
                .ToListAsync(cancellationToken);

            var targetLessons = request.Scope switch
            {
                UpdateScope.OnlyThis => allSeriesLessons.Where(l => l.Id == baseLesson.Id).ToList(),
                UpdateScope.ThisAndFollowing => allSeriesLessons.Where(l => l.StartDate >= baseLesson.StartDate).ToList(),
                UpdateScope.All => allSeriesLessons.ToList(),
                _ => throw new ArgumentOutOfRangeException()
            };

            TimeSpan dateShift = TimeSpan.Zero;
            if (request.StartDate.HasValue)
            {
                dateShift = request.StartDate.Value - baseLesson.StartDate;
            }

            foreach (var lesson in targetLessons)
            {
                if (request.StartDate.HasValue)
                {
                    lesson.StartDate = lesson.StartDate.Add(dateShift);
                }

                if (request.Duration.HasValue)
                    lesson.LessonInfo.Duration = request.Duration.Value;

                if (request.Price.HasValue)
                    lesson.LessonInfo.Price = request.Price.Value;

                if (request.MeetingLink != null)
                    lesson.LessonInfo.MeetingLink = request.MeetingLink;

                if (request.AbsentMustPay.HasValue)
                    lesson.LessonInfo.AbsentMustPay = request.AbsentMustPay.Value;

                if (request.State.HasValue)
                {
                    foreach (var attendance in lesson.Attendances)
                    {
                        attendance.State = request.State.Value;
                    }
                }

                lesson.LastUpdatedAt = DateTime.UtcNow;
            }

            if (request.Scope == UpdateScope.ThisAndFollowing || request.Scope == UpdateScope.All)
            {
                DateTime? targetEndDate = request.NewEndDate;

                if (request.NewSeriesCount.HasValue)
                {
                    targetEndDate = baseLesson.LessonSeries.StartDate.AddDays((request.NewSeriesCount.Value - 1) * 7);
                }

                if (targetEndDate.HasValue)
                {
                    var lessonsToRemove = allSeriesLessons.Where(l => l.StartDate > targetEndDate.Value).ToList();
                    if (lessonsToRemove.Any())
                    {
                        _context.Lessons.RemoveRange(lessonsToRemove);
                        allSeriesLessons.RemoveAll(l => lessonsToRemove.Contains(l));
                    }

                    var studentIds = baseLesson.Attendances.Select(a => a.StudentId).ToList();
                    var maxExistingDate = allSeriesLessons.Any() ? allSeriesLessons.Max(l => l.StartDate) : baseLesson.LessonSeries.StartDate;
                    var nextDate = maxExistingDate.AddDays(7);

                    var lessonsToAdd = new List<Lesson>();

                    while (nextDate <= targetEndDate.Value)
                    {
                        var newLesson = new Lesson
                        {
                            StartDate = nextDate,
                            LessonInfo = new LessonInfo
                            {
                                Duration = baseLesson.LessonInfo.Duration,
                                Price = baseLesson.LessonInfo.Price,
                                MeetingLink = baseLesson.LessonInfo.MeetingLink,
                                AbsentMustPay = baseLesson.LessonInfo.AbsentMustPay
                            },
                            GroupId = baseLesson.GroupId,
                            LessonSeriesId = baseLesson.LessonSeriesId,
                            Attendances = studentIds.Select(id => new Attendance
                            {
                                StudentId = id,
                                State = LessonState.Scheduled
                            }).ToList()
                        };

                        lessonsToAdd.Add(newLesson);
                        nextDate = nextDate.AddDays(7);
                    }

                    if (lessonsToAdd.Any())
                    {
                        _context.Lessons.AddRange(lessonsToAdd);
                    }

                    baseLesson.LessonSeries.EndDate = targetEndDate.Value;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return baseLesson.LessonSeriesId.Value;
        }
    }
}
