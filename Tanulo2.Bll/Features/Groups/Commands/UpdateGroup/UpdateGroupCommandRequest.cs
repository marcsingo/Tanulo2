using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Groups.Commands.UpdateGroup
{
    public class UpdateGroupCommandRequest : IRequest<int>
    {
        public int GroupId { get; set; }
        public string? Name { get; set; }

        // Opcionális LessonInfo módosítások
        public int? Duration { get; set; }
        public int? Price { get; set; }
        public string? MeetingLink { get; set; }
        public bool? AbsentMustPay { get; set; }

        // A diákok új listája (ID-k)
        public List<int>? StudentIds { get; set; }
    }
}