using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Queries.GetLessonById
{
    public class GetLessonByIdQueryHandler : IRequestHandler<GetLessonByIdQueryRequest, GetLessonByIdQueryResponse>
    {
        private readonly TanuloDBContext _context;

        public GetLessonByIdQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<GetLessonByIdQueryResponse> Handle(GetLessonByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var lesson = await _context.Lessons
                .AsNoTracking()
                .Include(l => l.Attendances)
                    .ThenInclude(a => a.Student)
                .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

            if (lesson == null)
            {
                throw new Exception($"A tanóra nem található az azonosítóval: {request.Id}");
            }

            return new GetLessonByIdQueryResponse
            {
                Id = lesson.Id,
                StartDate = lesson.StartDate,
                Duration = lesson.LessonInfo.Duration,
                Price = lesson.LessonInfo.Price,
                MeetingLink = lesson.LessonInfo.MeetingLink,
                AbsentMustPay = lesson.LessonInfo.AbsentMustPay,
                GroupId = lesson.GroupId,
                LessonSeriesId = lesson.LessonSeriesId,
                Attendances = lesson.Attendances.Select(a => new LessonAttendanceDto
                {
                    StudentId = a.StudentId,
                    StudentName = $"{a.Student.PersonInfo.LastName} {a.Student.PersonInfo.FirstName}",
                    State = a.State,
                    IsPaid = a.IsPaid,
                    CustomPrice = a.CustomPrice
                }).ToList()
            };
        }
    }
}