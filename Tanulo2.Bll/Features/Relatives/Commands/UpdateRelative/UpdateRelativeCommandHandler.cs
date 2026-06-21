using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Commands.UpdateRelative
{
    public class UpdateRelativeCommandHandler :
        IRequestHandler<UpdateRelativeCommandRequest, int>
    {
        private TanuloDBContext context;

        public UpdateRelativeCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(UpdateRelativeCommandRequest request, CancellationToken cancellationToken)
        {
            var relative = context.Relatives
                .Include(r => r.BillingAccount)
                .FirstOrDefault(r => r.Id == request.Id);
            if(relative == null)
            {
                throw new Exception("Relative not found");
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

            UpdateIfNotNull(request.FirstName, () => relative.PersonInfo.FirstName = request.FirstName!);
            
            UpdateIfNotNull(request.LastName, () => relative.PersonInfo.LastName = request.LastName!);
            UpdateIfNotNull(request.EmailAddress, () => relative.PersonInfo.EmailAddress = request.EmailAddress!);
            UpdateIfNotNull(request.PhoneNumber, () => relative.PersonInfo.PhoneNumber = request.PhoneNumber!);
            UpdateIfNotNull(request.Comment, () => relative.PersonInfo.Comment = request.Comment!);
            UpdateIfNotNull(request.AskForLessonStartNotification, () => relative.AskForLessonStartNotification = (bool)request.AskForLessonStartNotification!);

            if (relative.BillingAccount.Address == null &&
               (request.ZipCode != null || request.City != null || request.Street != null))
            {
                relative.BillingAccount.Address = new AddressInfo();
            }

            UpdateIfNotNull(request.ZipCode, () => relative.BillingAccount.Address.ZipCode = request.ZipCode!);
            UpdateIfNotNull(request.City, () => relative.BillingAccount.Address.City = request.City!);
            UpdateIfNotNull(request.Street, () => relative.BillingAccount.Address.Street = request.Street!);

            if (isAnyDataChanged)
            {
                relative.LastUpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync(cancellationToken);
            }

            return relative.Id;
        }
    }
}
