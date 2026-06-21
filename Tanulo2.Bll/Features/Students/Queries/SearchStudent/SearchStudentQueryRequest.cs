using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Queries.SearchStudent
{
    public class SearchStudentQueryRequest : IRequest<SearchStudentQueryResponse>
    {
        public string? SearchTerm { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
