using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Commands.ArchiveStudent
{
    public class ArchiveStudentCommandHandler : IRequestHandler<ArchiveStudentCommandRequest, int>
    {
        private readonly TanuloDBContext context;

        public ArchiveStudentCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(ArchiveStudentCommandRequest request, CancellationToken cancellationToken)
        {
            var student = await context.Students
                .Include(s => s.BillingAccount)
                .Include(s => s.Relative)
                    .ThenInclude(r => r.Students)
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.Lesson)
                        .ThenInclude(l => l.Attendances)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (student == null)
            {
                throw new Exception($"Nem található diák a következő azonosítóval: {request.Id}");
            }

            if(request.Recursively)
            {
                if(student.Relative?.Students.Count == 1)
                {
                    student.Relative.IsArchived = request.Archive;
                    if(student.BillingAccountId == student.Relative.BillingAccountId)
                    {
                        student.BillingAccount.IsArchived = request.Archive;
                    }
                }
                if(student.Relative == null)
                {
                    student?.BillingAccount.IsArchived = request.Archive;
                }
                foreach(var a in student.Attendances)
                {
                    if(a.Lesson.Attendances.Count == 1)
                    {
                        a.Lesson.IsArchived = request.Archive;
                    }
                    a.IsArchived = request.Archive;
                }


            }


            student.IsArchived = request.Archive;
            await context.SaveChangesAsync(cancellationToken);

            return student.Id;

        }
    }
}
