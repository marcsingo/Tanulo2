using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.Students.Queries.GetStudentById
{


    public class GetStudentByIdQuery : IRequest<GetStudentByIdQueryResponse>
    {
        public int Id { get; set; }
    }
}
