using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Commands.UpdateStudent
{
    public class UpdateStudentDataCommandHandler : IRequestHandler<UpdateStudentDataCommandRequest, int>
    {
        private readonly TanuloDBContext context;
        public UpdateStudentDataCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(UpdateStudentDataCommandRequest request, CancellationToken cancellationToken)
        {
            var student = await context.Students
                .Include(s => s.Relative)
                .Include(s => s.BillingAccount)
                    .ThenInclude(b => b.Address)
                .Include(s => s.BillingAccount)
                    .ThenInclude(b => b.Payments) 
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (student == null) { 
                throw new Exception($"A tanuló nem található az azonosítóval: {request.Id}");
            }

            if(request.RelativeId.HasValue && request.DetachRelative.HasValue && request.DetachRelative == true)
            {
                throw new Exception("Nem lehet leválasztani és új rokont hozzárendelni egyszerre. Válassza ki az egyik műveletet.");
            }


            bool isAnyDataChanged = false;

            void UpdateIfNotNull(object? newValue, Action updateAction)
            {
                if (newValue is not null)
                {
                    updateAction();
                    isAnyDataChanged = true;
                }
            }


            UpdateIfNotNull(request.FirstName, () => student.PersonInfo.FirstName = request.FirstName);
            UpdateIfNotNull(request.LastName, () => student.PersonInfo.LastName = request.LastName);
            UpdateIfNotNull(request.EmailAddress, () => student.PersonInfo.EmailAddress = request.EmailAddress);
            UpdateIfNotNull(request.PhoneNumber, () => student.PersonInfo.PhoneNumber = request.PhoneNumber);
            UpdateIfNotNull(request.Comment, () => student.PersonInfo.Comment = request.Comment);
            UpdateIfNotNull(request.Password, () => student.PersonInfo.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password));
            UpdateIfNotNull(request.LessonDuration, () => student.LessonInfo.Duration = (int)request.LessonDuration);
            UpdateIfNotNull(request.LessonPrice, () => student.LessonInfo.Price = (int)request.LessonPrice);
            UpdateIfNotNull(request.LessonMeetingLink, () => student.LessonInfo.MeetingLink = request.LessonMeetingLink);
            UpdateIfNotNull(request.LessonAbsentMustPay, () => student.LessonInfo.AbsentMustPay = (bool)request.LessonAbsentMustPay);

            if(student.Relative == null) {
                if (student.BillingAccount.Address == null &&
                   (request.ZipCode != null || request.City != null || request.Street != null))
                {
                    student.BillingAccount.Address = new AddressInfo();
                }
                UpdateIfNotNull(request.ZipCode, () => student.BillingAccount.Address.ZipCode = request.ZipCode);
                UpdateIfNotNull(request.City, () => student.BillingAccount.Address.City = request.City);
                UpdateIfNotNull(request.Street, () => student.BillingAccount.Address.Street = request.Street);
            }


            if(request.DetachRelative != null)
            {
                if(request.DetachRelative == true)
                {
                    if(student.RelativeId == null) {
                        throw new Exception("A tanulóhoz nincs rokon hozzárendelve, így nem lehet leválasztani.");
                    }
                    if (request.ZipCode == null || request.City == null || request.Street == null) { 
                        throw new Exception("Szülő leválasztásához meg kell adni a címinformációkat (ZipCode, City, Street)");
                    }
                    Tanulo2.Dal.Model.BillingAccount billingAccount = new()
                    {
                        Balance = 0,
                        Payments = new List<Payment>(),
                        Address = new AddressInfo { 
                            ZipCode = request.ZipCode,
                            City = request.City,
                            Street = request.Street,
                        }
                    };
                    context.BillingAccounts.Add(billingAccount);

                    student.RelativeId = null;
                    student.Relative = null;

                    student.BillingAccount = billingAccount;

                    isAnyDataChanged = true;
                }
            }

            if(request.RelativeId.HasValue)
            {
                var relative = await context.Relatives
                    .Include(r => r.BillingAccount)
                    .FirstOrDefaultAsync(x => x.Id == request.RelativeId.Value, cancellationToken);
                if (relative == null)
                {
                    throw new Exception($"A rokon nem található az azonosítóval: {request.RelativeId}");
                }

                var oldBillingAccount = student.BillingAccount;
                bool wasIndependent = student.RelativeId == null;

                
                foreach(var p in student.BillingAccount.Payments.ToList())
                {
                    p.BillingAccount = relative.BillingAccount;
                    p.BillingAccountId = relative.BillingAccount.Id;
                }


                student.Relative = relative;
                student.RelativeId = relative.Id;

                student.BillingAccountId = relative.BillingAccount.Id;
                student.BillingAccount = relative.BillingAccount;


                if (oldBillingAccount != null && wasIndependent)
                {
                    context.BillingAccounts.Remove(oldBillingAccount);
                }
            }

            if(isAnyDataChanged)
            {
                student.LastUpdatedAt = DateTime.UtcNow;
            }


            await context.SaveChangesAsync(cancellationToken);


            return student.Id;
        }
    }
}
