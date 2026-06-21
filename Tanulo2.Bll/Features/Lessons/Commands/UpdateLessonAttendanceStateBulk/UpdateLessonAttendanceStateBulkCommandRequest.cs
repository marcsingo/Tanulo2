using MediatR;
using System.Collections.Generic;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.BulkUpdateLessonsState
{
    public class BulkUpdateLessonsStateCommandRequest : IRequest<int>
    {
        public List<int> LessonIds { get; set; } = new();
        public LessonState State { get; set; }
    }
}