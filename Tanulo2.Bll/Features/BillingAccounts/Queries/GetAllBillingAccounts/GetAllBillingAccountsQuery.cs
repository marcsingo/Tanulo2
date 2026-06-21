using MediatR;
using System;
using System.Collections.Generic;

namespace Tanulo2.Bll.Features.BillingAccounts.Queries.GetAllBillingAccounts
{
    public class GetAllBillingAccountsQueryRequest : IRequest<List<BillingAccountDto>>
    {
    }

    public class BillingAccountDto
    {
        public int Id { get; set; }
        public int Balance { get; set; }

        public string? OwnerName { get; set; }
        public string? OwnerType { get; set; }   // "Student" | "Relative" | "Ismeretlen"
        public int? OwnerId { get; set; }

        public AddressDto? Address { get; set; }
        public List<PaymentItemDto> Payments { get; set; } = new();
    }

    public class AddressDto
    {
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
    }

    public class PaymentItemDto
    {
        public int Id { get; set; }
        public int Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
