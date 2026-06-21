using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Groups.Queries.GetGroups
{
    public class GetGroupsQueryRequest : IRequest<GetGroupsQueryResponse>
    {
        // Egyetlen keresőmező, ami csoportra és diákra is szűr
        public string? SearchTerm { get; set; }
    }

    public class GetGroupsQueryResponse
    {
        public List<GroupLookupDto> ActiveGroups { get; set; } = new();
        public List<GroupLookupDto> ArchivedGroups { get; set; } = new();
    }

    public class GroupLookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int Price { get; set; }
        public int StudentCount { get; set; }
        public List<string> StudentNames { get; set; } = new();
    }
}