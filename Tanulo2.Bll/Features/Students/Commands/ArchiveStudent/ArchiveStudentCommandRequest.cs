using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Commands.ArchiveStudent
{
    public class ArchiveStudentCommandRequest : IRequest<int>
    {
        public int Id { get; set; }
        public bool Archive { get; set; }
        public bool Recursively { get; set; }
    }
}
