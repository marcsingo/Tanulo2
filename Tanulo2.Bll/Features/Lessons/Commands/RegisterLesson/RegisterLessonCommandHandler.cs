using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.RegisterLesson
{
    public class RegisterLessonCommandHandler : IRequestHandler<RegisterLessonCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public RegisterLessonCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterLessonCommandRequest request, CancellationToken cancellationToken)
        {
            bool hasStudents = request.StudentIds != null && request.StudentIds.Any();
            bool hasGroup = request.GroupId.HasValue;

            if (!hasStudents && !hasGroup)
            {
                throw new Exception("Meg kell adni legalább egy diákot (StudentIds) vagy egy csoportot (GroupId)!");
            }
            if (hasStudents && hasGroup)
            {
                throw new Exception("Nem adhatsz meg egyszerre diáklistát és csoportot is! Válassz az egyikből.");
            }

            var attendances = new List<Attendance>();
            LessonInfo? defaultLessonInfo = null;

            if (hasGroup)
            {
                var group = await _context.Groups
                    .Include(g => g.Students)
                    .FirstOrDefaultAsync(g => g.Id == request.GroupId.Value, cancellationToken);

                if (group == null) throw new Exception("A megadott csoport nem található.");

                defaultLessonInfo = group.LessonInfo;

                foreach (var student in group.Students)
                {
                    attendances.Add(new Attendance { StudentId = student.Id, State = LessonState.Scheduled });
                }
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

                foreach (var student in students)
                {
                    attendances.Add(new Attendance { StudentId = student.Id, State = LessonState.Scheduled });
                }
            }

            var finalLessonInfo = new LessonInfo
            {
                Duration = request.Duration ?? defaultLessonInfo?.Duration ?? 60, 
                Price = request.Price ?? defaultLessonInfo?.Price ?? 0,
                MeetingLink = request.MeetingLink ?? defaultLessonInfo?.MeetingLink ?? "",
                AbsentMustPay = request.AbsentMustPay ?? defaultLessonInfo?.AbsentMustPay ?? false
            };

            var lesson = new Lesson
            {
                StartDate = request.StartDate,
                LessonInfo = finalLessonInfo,
                GroupId = request.GroupId,
                Attendances = attendances 
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync(cancellationToken);

            return lesson.Id;
        }
    }
}