using MediatR;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Tanulo2.Bll.Features.Students.Queries.GetAllStudent;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.SearchStudent
{
    public class SearchStudentResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;

        public static Expression<Func<Student, SearchStudentResponse>> Projection => Student => new SearchStudentResponse
        {
            Id = Student.Id,
            FirstName = Student.PersonInfo.FirstName,
            LastName = Student.PersonInfo.LastName,
            EmailAddress = Student.PersonInfo.EmailAddress
        };
    }

    public class SearchStudentQueryResponse
    {
        public int TotalCount { get; set; }
        public List<SearchStudentResponse> Items { get; set; } = new();
    }

    
}
