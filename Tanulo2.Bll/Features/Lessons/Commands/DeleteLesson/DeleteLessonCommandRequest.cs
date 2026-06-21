using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Lessons.Commands.DeleteLesson
{
    public class DeleteLessonCommandRequest : IRequest<int>
    {
        public int LessonId { get; set; }
    }
}
