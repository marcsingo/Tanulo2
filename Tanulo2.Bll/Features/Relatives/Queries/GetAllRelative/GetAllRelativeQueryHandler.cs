using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelative
{
    public class GetAllRelativeQueryHandler : IRequestHandler<GetAllRelativeQueryRequest, List<GetAllRelativeQueryResponse>>
    {
        private TanuloDBContext context;

        public GetAllRelativeQueryHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<List<GetAllRelativeQueryResponse>> Handle(GetAllRelativeQueryRequest request, CancellationToken cancellationToken)
        {
            return await context.Relatives
                .AsNoTracking()
                .Select(GetAllRelativeQueryResponse.Projection)
                .ToListAsync(cancellationToken);
        }
    }
}
