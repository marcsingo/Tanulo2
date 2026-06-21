using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Lessons.Commands.UpdateLessonSeries
{
    public enum UpdateScope
    {
        OnlyThis = 0,
        ThisAndFollowing = 1,
        All = 2
    }

    public class UpdateLessonSeriesCommandRequest : IRequest<int>
    {
        public int LessonId { get; set; }
        public UpdateScope Scope { get; set; }

        public DateTime? StartDate { get; set; }
        public int? Duration { get; set; }
        public int? Price { get; set; }
        public LessonState? State { get; set; }
        public string? MeetingLink { get; set; }
        public bool? AbsentMustPay { get; set; }

        public int? NewSeriesCount { get; set; }
        public DateTime? NewEndDate { get; set; }
    }
}
