using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Commands.DeleteStudent
{
    public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommandRequest, int>
    {
        private readonly TanuloDBContext context;
        public DeleteStudentCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }
        public async Task<int> Handle(DeleteStudentCommandRequest request, CancellationToken cancellationToken)
        {
            var student = await context.Students
                .IgnoreQueryFilters()
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.Lesson)
                        .ThenInclude(l => l.Attendances)
                .Include(s => s.BillingAccount)
                .Include(s => s.Relative)
                    .ThenInclude(r => r.Students)
                .Where(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if(student == null) throw new Exception("Nincs a megadott azonosítóval tanuló!");

            if(!student.IsArchived) throw new Exception("Csak archivált tanuló törölhető!");

            

            foreach(var a in student.Attendances)
            {
                if(a.Lesson.Attendances.Count == 1)
                {
                    context.Lessons.Remove(a.Lesson);
                }
            }

            if(student.Relative != null)
            {
                if(student.Relative.Students.Count == 1)
                {
                    context.Relatives.Remove(student.Relative);
                    if(student.BillingAccount != null)
                    {
                        context.BillingAccounts.Remove(student.BillingAccount);
                    }
                } else
                {
                    if(student.BillingAccount != null && student.BillingAccountId != student.Relative.BillingAccountId)
                    {
                        context.BillingAccounts.Remove(student.BillingAccount);
                    }
                }
            }

            context.Students.Remove(student);
            await context.SaveChangesAsync(cancellationToken);

            return request.Id;

        }
    }
}
