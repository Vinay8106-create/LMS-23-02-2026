using Galaxy.Domain.Models;
using System;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestNotes : BaseEntity
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredOn { get; set; }
        public virtual User? EnteredByUserFullName { get; set; }

        // Optional: Navigation property for EF Core
        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
