using Galaxy.Domain.Models;
using System;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ChangedDate { get; set; }

        // Optional: Navigation property for EF Core
        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
