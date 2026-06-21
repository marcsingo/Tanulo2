using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Lessons.Commands.DeleteLessonSeries
{
    public enum DeleteLessonScope
    {
        OnlyThis = 0,
        ThisAndFollowing = 1
    }

    public class DeleteLessonSeriesCommandRequest : IRequest<int>
    {
        public int LessonId { get; set; }
        public DeleteLessonScope Scope { get; set; }
    }
}
