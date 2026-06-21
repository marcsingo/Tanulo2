using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.Students.Queries.GetAllStudent
{
    public class GetAllStudentQuery : IRequest<GetAllStudentsListResponse>
    {
    }

    public class GetAllStudentsListResponse
    {
        public List<GetAllStudentsQueryResponse> ActiveStudents { get; set; } = new();
        public List<GetAllStudentsQueryResponse> ArchivedStudents { get; set; } = new();
    }
}
