using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Relatives.Queries.GetAllRelativeById
{
    public class GetRelativeByIdQueryResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Comment { get; set; } = null!;
        public bool? AskForLessonStartNotification { get; set; }
        public List<int> Students { get; set; } = new();
        public int BillingAccountId { get; set; }

        public static Expression<Func<Relative, GetRelativeByIdQueryResponse>> Projection => Relative => new GetRelativeByIdQueryResponse
        {
            Id = Relative.Id,
            FirstName = Relative.PersonInfo.FirstName,
            LastName = Relative.PersonInfo.LastName,
            EmailAddress = Relative.PersonInfo.EmailAddress,
            PhoneNumber = Relative.PersonInfo.PhoneNumber,
            Comment = Relative.PersonInfo.Comment,
            AskForLessonStartNotification = Relative.AskForLessonStartNotification,
            Students = Relative.Students.Select(s => s.Id).ToList(),
            BillingAccountId = Relative.BillingAccountId
         };

    }
}
