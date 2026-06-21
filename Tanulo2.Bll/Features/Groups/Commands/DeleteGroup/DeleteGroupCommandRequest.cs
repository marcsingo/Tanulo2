using MediatR;

namespace Tanulo2.Bll.Features.Groups.Commands.DeleteGroup
{
    public class DeleteGroupCommandRequest : IRequest<int>
    {
        public int GroupId { get; set; }
        public bool IsRecursive { get; set; }
    }
}