using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.DeleteStudent
{
    public class DeleteStudentCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
    }
}
