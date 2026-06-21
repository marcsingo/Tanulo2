using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Commands.RegisterStudent
{
    internal class RegisterStudentCommandHandler : IRequestHandler<RegisterStudentCommandRequest, int>
    {
        private readonly TanuloDBContext _dbContext;

        // A DbContext-et a Dependency Injection konténer biztosítja
        public RegisterStudentCommandHandler(TanuloDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Handle(RegisterStudentCommandRequest request, CancellationToken cancellationToken)
        {
            Student student = new();

            student.PersonInfo = new PersonInfo
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                EmailAddress = request.EmailAddress,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                PhoneNumber = request.PhoneNumber,
                Comment = request.Comment
            };

            if(request.RelativeId != null)
            {
                var relative = await _dbContext.Relatives
                    .Include(r => r.BillingAccount)
                    .Where(r => r.Id == request.RelativeId)
                    .FirstOrDefaultAsync();
                if (relative == null) throw new Exception($"Nincs {request.RelativeId} id-vel rendelkező hhozzátartozó.");
                student.BillingAccount = relative.BillingAccount;
                student.Relative = relative;
            } else
            {
                student.BillingAccount = new Tanulo2.Dal.Model.BillingAccount
                {
                    Address = new AddressInfo
                    {
                        ZipCode = request.ZipCode,
                        City = request.City,
                        Street = request.Street
                    },
                    Balance = request.BillingAccountInitialBalance
                };
            }

            student.LessonInfo = new LessonInfo
            {
                Duration = request.LessonDuration,
                Price = request.LessonPrice,
                MeetingLink = request.MeetingLink,
                AbsentMustPay = request.AbsentMustPay
            };



            _dbContext.Students.Add(student);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return student.Id;
        }

    }
}
