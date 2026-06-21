using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToStudent
{
    public class RegisterPaymentToStudentCommandHandler : IRequestHandler<RegisterPaymentToStudentCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public RegisterPaymentToStudentCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterPaymentToStudentCommandRequest request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .Include(s => s.BillingAccount)
                    .ThenInclude(b => b.Payments) 
                .Include(s => s.Relative)
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.Lesson)
                .FirstOrDefaultAsync(s => s.Id == request.StudentId, cancellationToken);

            if (student == null)
            {
                throw new Exception("Nincs ilyen tanuló");
            }

            if (student.RelativeId != null)
            {
                throw new Exception("Ennek a tanulónak van hozzátartozója, kérjük, a hozzátartozóhoz rögzítse a befizetést!");
            }

            if (request.Amount <= 0)
            {
                throw new Exception("Valós pénzmennyiséget lehet csak megadni (nagyobb, mint 0).");
            }

            Payment payment = new Payment
            {
                Amount = request.Amount,
                BillingAccount = student.BillingAccount,
                BillingAccountId = student.BillingAccountId,
            };

            student.BillingAccount.Balance += request.Amount;
            _context.Payments.Add(payment);

            var unpaidAttendances = student.Attendances
                .Where(a => a.IsPaid == false)
                .Where(a => a.State == LessonState.Completed || (a.Lesson.LessonInfo.AbsentMustPay && a.State == LessonState.Absent))
                .OrderBy(a => a.Lesson.StartDate) 
                .ToList();

            foreach (var a in unpaidAttendances)
            {
                int price = a.CustomPrice ?? a.Lesson.LessonInfo.Price;

                if (student.BillingAccount.Balance - price < 0)
                {
                    break;
                }

                student.BillingAccount.Balance -= price;

                a.IsPaid = true;

                student.BillingAccount.Payments.Add(new Payment
                {
                    Amount = -price, 
                    BillingAccount = student.BillingAccount,
                    BillingAccountId = student.BillingAccountId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            return payment.Id;
        }
    }
}