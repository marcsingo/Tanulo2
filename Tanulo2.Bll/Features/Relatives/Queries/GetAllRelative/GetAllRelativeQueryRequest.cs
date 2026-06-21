using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelative
{
    public class GetAllRelativeQueryRequest : IRequest<List<GetAllRelativeQueryResponse>>
    {
    }
}
