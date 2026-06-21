using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Bll.Features.BillingAccounts.Commands.RegisterPaymentToStudent
{
    public class RegisterPaymentToStudentCommandRequest : IRequest<int>
    {
        public int StudentId { get; set; }
        public int Amount { get; set; }
    }
}
