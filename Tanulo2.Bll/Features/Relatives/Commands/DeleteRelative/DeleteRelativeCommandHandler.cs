using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Commands.DeleteRelative
{
    public class DeleteRelativeCommandHandler :
        IRequestHandler<DeleteRelativeCommandRequest, int>
    {
        private TanuloDBContext context;

        public DeleteRelativeCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(DeleteRelativeCommandRequest request, CancellationToken cancellationToken)
        {
            var relative = await context.Relatives
                .Include(r => r.Students)
                .Include(r => r.BillingAccount)
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

            if (relative == null) throw new Exception("Nem található a relítive");

            if(relative.Students.Count > 0)
            {
                throw new Exception("Csak olyan relative törölhető akinek nincs tanulója");
            }

            context.Relatives.Remove(relative);

            if (relative.BillingAccount != null)
            {
                context.BillingAccounts.Remove(relative.BillingAccount);
            }


            await context.SaveChangesAsync(cancellationToken);

            return request.Id;
        }
    }
}
