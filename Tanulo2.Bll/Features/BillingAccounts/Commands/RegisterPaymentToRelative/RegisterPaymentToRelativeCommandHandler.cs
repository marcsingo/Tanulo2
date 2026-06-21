using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToRelative
{
    public class RegisterPaymentToRelativeCommandHandler : IRequestHandler<RegisterPaymentToRelativeCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public RegisterPaymentToRelativeCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterPaymentToRelativeCommandRequest request, CancellationToken cancellationToken)
        {
            var relative = await _context.Relatives
                .Include(r => r.BillingAccount)
                    .ThenInclude(b => b.Payments)
                .Include(r => r.Students) 
                    .ThenInclude(s => s.Attendances) 
                        .ThenInclude(a => a.Lesson) 
                .FirstOrDefaultAsync(r => r.Id == request.RelativeId, cancellationToken);

            if (relative == null)
            {
                throw new Exception("Nincs ilyen hozzátartozó az adatbázisban.");
            }

            if (request.Amount <= 0)
            {
                throw new Exception("Valós pénzmennyiséget lehet csak megadni (nagyobb, mint 0).");
            }

            Payment payment = new Payment
            {
                Amount = request.Amount,
                BillingAccount = relative.BillingAccount,
                BillingAccountId = relative.BillingAccountId,
            };

            relative.BillingAccount.Balance += request.Amount;
            _context.Payments.Add(payment);

            var allUnpaidAttendances = relative.Students
                .SelectMany(s => s.Attendances)
                .Where(a => a.IsPaid == false)
                .Where(a => a.State == LessonState.Completed || (a.Lesson.LessonInfo.AbsentMustPay && a.State == LessonState.Absent))
                .OrderBy(a => a.Lesson.StartDate) 
                .ToList();

            foreach (var a in allUnpaidAttendances)
            {
                int price = a.CustomPrice ?? a.Lesson.LessonInfo.Price;

                if (relative.BillingAccount.Balance - price < 0)
                {
                    break;
                }

                relative.BillingAccount.Balance -= price;

                a.IsPaid = true;

                relative.BillingAccount.Payments.Add(new Payment
                {
                    Amount = -price,
                    BillingAccount = relative.BillingAccount,
                    BillingAccountId = relative.BillingAccountId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            return payment.Id;
        }
    }
}