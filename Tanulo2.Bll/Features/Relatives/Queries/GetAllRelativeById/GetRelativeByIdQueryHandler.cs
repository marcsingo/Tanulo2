using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelativeById
{
    public class GetRelativeByIdQueryHandler :
        IRequestHandler<GetRelativeByIdQueryRequest, GetRelativeByIdQueryResponse>
    {
        TanuloDBContext context;

        public GetRelativeByIdQueryHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<GetRelativeByIdQueryResponse> Handle(GetRelativeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var relative = await context.Relatives
                .AsNoTracking()
                .Select(GetRelativeByIdQueryResponse.Projection)
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
            if (relative == null) {
                throw new Exception("Ezzel az id-val nincs rokon");
            }

            return relative;
        }
    }
}
