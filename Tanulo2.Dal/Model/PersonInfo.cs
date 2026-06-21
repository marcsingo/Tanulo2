using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class PersonInfo
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string EmailAddress { get; set; }
        public string PhoneNumber { get; set; } = "";
        public required string PasswordHash { get; set; } = "";
        //public Address Address { get; set; } = null!;
        public string Comment { get; set; } = "";
    }
}
