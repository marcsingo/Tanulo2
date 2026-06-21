using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.BillingAccounts.Queries.GetAllBillingAccounts
{
    public class GetAllBillingAccountsQueryHandler
        : IRequestHandler<GetAllBillingAccountsQueryRequest, List<BillingAccountDto>>
    {
        private readonly TanuloDBContext _context;

        public GetAllBillingAccountsQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<List<BillingAccountDto>> Handle(
            GetAllBillingAccountsQueryRequest request,
            CancellationToken cancellationToken)
        {
            var accounts = await _context.BillingAccounts
                .AsNoTracking()
                .Include(b => b.Payments)
                .Include(b => b.Address)
                .ToListAsync(cancellationToken);

            // Tulajdonosok meghatározásához lekérjük a tanulókat és szülőket
            // Csak aktív (nem archivált) tulajdonosok — a Global Query Filter automatikusan szűr
            var students = await _context.Students
                .AsNoTracking()
                .Select(s => new
                {
                    s.BillingAccountId,
                    s.Id,
                    Name = s.PersonInfo.LastName + " " + s.PersonInfo.FirstName
                })
                .ToListAsync(cancellationToken);

            var relatives = await _context.Relatives
                .AsNoTracking()
                .Select(r => new
                {
                    r.BillingAccountId,
                    r.Id,
                    Name = r.PersonInfo.LastName + " " + r.PersonInfo.FirstName
                })
                .ToListAsync(cancellationToken);

            var studentsByAccount = students.ToLookup(s => s.BillingAccountId);
            var relativeByAccount = relatives.ToDictionary(r => r.BillingAccountId);

            var result = new List<BillingAccountDto>();

            foreach (var b in accounts)
            {
                string? ownerName = null;
                string? ownerType = null;
                int? ownerId = null;

                if (relativeByAccount.TryGetValue(b.Id, out var rel))
                {
                    ownerName = rel.Name;
                    ownerType = "Relative";
                    ownerId = rel.Id;
                }
                else if (studentsByAccount[b.Id].Any())
                {
                    var student = studentsByAccount[b.Id].First();
                    ownerName = student.Name;
                    ownerType = "Student";
                    ownerId = student.Id;
                }
                else
                {
                    // Nincs aktív tulajdonos — kihagyjuk
                    continue;
                }

                result.Add(new BillingAccountDto
                {
                    Id = b.Id,
                    Balance = b.Balance,
                    OwnerName = ownerName,
                    OwnerType = ownerType,
                    OwnerId = ownerId,
                    Address = b.Address == null ? null : new AddressDto
                    {
                        ZipCode = b.Address.ZipCode,
                        City = b.Address.City,
                        Street = b.Address.Street
                    },
                    Payments = b.Payments
                        .OrderByDescending(p => p.CreatedAt)
                        .Select(p => new PaymentItemDto
                        {
                            Id = p.Id,
                            Amount = p.Amount,
                            PaidAt = p.CreatedAt
                        })
                        .ToList()
                });
            }

            result.Sort((a, b) => string.Compare(a.OwnerName, b.OwnerName, System.StringComparison.OrdinalIgnoreCase));

            return result;
        }
    }
}
