using MediatR;
using System;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Lessons.Commands.RegisterLessonSeries
{
    public class RegisterLessonSeriesCommandRequest : IRequest<int>
    {
        public List<int>? StudentIds { get; set; }
        public int? GroupId { get; set; }

        public int? Duration { get; set; }
        public int? Price { get; set; }
        public string? MeetingLink { get; set; }
        public bool? AbsentMustPay { get; set; }

        public DateTime StartDate { get; set; }    
        public TimeSpan StartTime { get; set; }     
        public DayOfWeek DayOfWeek { get; set; }    
        public int? SeriesCount { get; set; }       
        public DateTime? EndDate { get; set; }      
    }
}