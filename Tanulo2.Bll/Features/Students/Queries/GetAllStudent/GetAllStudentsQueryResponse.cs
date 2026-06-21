using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.GetAllStudent
{
    public class GetAllStudentsQueryResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public bool IsArchived { get; set; }

        public static Expression<Func<Student, GetAllStudentsQueryResponse>> Projection => Student => new GetAllStudentsQueryResponse
        {
            Id = Student.Id,
            FirstName = Student.PersonInfo.FirstName,
            LastName = Student.PersonInfo.LastName,
            EmailAddress = Student.PersonInfo.EmailAddress,
            IsArchived = Student.IsArchived
        };

    }
}
