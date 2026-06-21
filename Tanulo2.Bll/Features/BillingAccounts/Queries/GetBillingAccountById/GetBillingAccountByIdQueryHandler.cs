using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.BillingAccount.Queries.GetBillingAccountById
{
    public class GetBillingAccountByIdQueryHandler : IRequestHandler<GetBillingAccountByIdQueryRequest, GetBillingAccountByIdQueryResponse>
    {
        private readonly TanuloDBContext _context;

        public GetBillingAccountByIdQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<GetBillingAccountByIdQueryResponse> Handle(GetBillingAccountByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var billingAccount = await _context.BillingAccounts
                .AsNoTracking()
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

            if (billingAccount == null)
            {
                throw new Exception($"A számlázási fiók nem található az azonosítóval: {request.Id}");
            }

            var response = new GetBillingAccountByIdQueryResponse
            {
                Id = billingAccount.Id,
                Balance = billingAccount.Balance,
                Address = new AddressInfoDto
                {
                    ZipCode = billingAccount.Address?.ZipCode,
                    City = billingAccount.Address?.City,
                    Street = billingAccount.Address?.Street
                },
                Payments = billingAccount.Payments.Select(p => new PaymentDto
                {
                    Id = p.Id,
                    Amount = p.Amount
                }).ToList()
            };

            return response;
        }
    }
}