using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Commands.RegisterRelative
{
    public class RegisterRelativeCommandHandler :
        IRequestHandler<RegisterRelativeCommandRequest, int>

    {
        private TanuloDBContext context;
        public RegisterRelativeCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(RegisterRelativeCommandRequest request, CancellationToken cancellationToken)
        {
            Relative relative = new();
            relative.PersonInfo = new PersonInfo
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                EmailAddress = request.EmailAddress,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Comment = request.Comment ?? ""
            };
            relative.AskForLessonStartNotification = request.AskForLessonStartNotification;

            relative.BillingAccount = new Tanulo2.Dal.Model.BillingAccount
            {
                Balance = 0,
                Address = new AddressInfo
                {
                    City = request.City,
                    ZipCode = request.ZipCode,
                    Street = request.Street
                }
            };

            context.Relatives.Add(relative);
            await context.SaveChangesAsync(cancellationToken);

            return relative.Id;

        }
    }
}
