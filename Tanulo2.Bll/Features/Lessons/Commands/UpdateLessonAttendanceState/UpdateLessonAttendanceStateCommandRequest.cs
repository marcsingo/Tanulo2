using MediatR;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateAttendanceState
{
    public class UpdateAttendanceStateCommandRequest : IRequest<int>
    {
        public int LessonId { get; set; }
        public int StudentId { get; set; }
        public LessonState State { get; set; }
    }
}