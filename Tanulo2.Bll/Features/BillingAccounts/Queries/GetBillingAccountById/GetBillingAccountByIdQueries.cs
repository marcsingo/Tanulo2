using MediatR;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.BillingAccount.Queries.GetBillingAccountById
{
    public class GetBillingAccountByIdQueryRequest : IRequest<GetBillingAccountByIdQueryResponse>
    {
        public int Id { get; set; }
    }

    public class GetBillingAccountByIdQueryResponse
    {
        public int Id { get; set; }
        public int Balance { get; set; }
        public AddressInfoDto Address { get; set; } = null!;
        public List<PaymentDto> Payments { get; set; } = new();
    }

    public class AddressInfoDto
    {
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
    }

    public class PaymentDto
    {
        public int Id { get; set; }
        public int Amount { get; set; }
    }
}