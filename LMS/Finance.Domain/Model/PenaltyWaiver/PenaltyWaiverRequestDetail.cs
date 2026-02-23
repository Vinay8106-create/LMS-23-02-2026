using Galaxy.Domain.Models;
using System;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestDetail : BaseEntity
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public long InsurancePolicyId { get; set; }
        public decimal OutstandingPenaltyAmount { get; set; }
        public decimal RequestedWaiverAmount { get; set; }
        public decimal ApprovedWaiverAmount { get; set; }

        // Optional: Navigation property for EF Core
        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
