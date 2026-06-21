using MediatR;

namespace Tanulo2.Bll.Features.Groups.Commands.ArchiveGroup
{
    public class ArchiveGroupCommandRequest : IRequest<int>
    {
        public int GroupId { get; set; }
        public bool IsRecursive { get; set; }
    }
}