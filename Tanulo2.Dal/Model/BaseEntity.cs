using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt { get; set; }
        public bool IsArchived { get; set; } = false;

    }
}
