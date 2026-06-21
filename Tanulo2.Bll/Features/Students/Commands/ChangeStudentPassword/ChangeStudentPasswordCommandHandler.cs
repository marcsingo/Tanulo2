using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Commands.ChangeStudentPassword
{
    public class ChangeStudentPasswordCommandHandler : IRequestHandler<ChangeStudentPasswordCommandRequest, int>
    {
        private TanuloDBContext context;
        public ChangeStudentPasswordCommandHandler(TanuloDBContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(ChangeStudentPasswordCommandRequest request, CancellationToken cancellationToken)
        {
            var student = await context.Students
                .Where(s => s.Id == request.Id)
                .FirstOrDefaultAsync();

            if (student == null) throw new Exception("nincs ilyen tanulo");

            return request.Id;
        }
    }
}
