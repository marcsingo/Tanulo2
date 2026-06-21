using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelative
{
    public class GetAllRelativeQueryResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;

        public static Expression<Func<Relative, GetAllRelativeQueryResponse>> Projection => relative => new GetAllRelativeQueryResponse
        {
            Id = relative.Id,
            FirstName = relative.PersonInfo.FirstName,
            LastName = relative.PersonInfo.LastName,
            EmailAddress = relative.PersonInfo.EmailAddress
        };
    }
}
