using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelativeById
{
    public class GetRelativeByIdQueryRequest : IRequest<GetRelativeByIdQueryResponse>
    {
        public int Id { get; set; }
    }
}
