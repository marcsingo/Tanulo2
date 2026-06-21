using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.ChangeStudentPassword
{
    public class ChangeStudentPasswordCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
        public string NewPassword { get; set; } = null!;
        public string OldPassword { get; set; } = null!;
    }
}
