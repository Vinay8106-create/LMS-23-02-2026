using Galaxy.Domain.Models;
using Galaxy.Workflow.Runtime.Domain.Models;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestAssignedOfficer : BaseEntity
    {

        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public string AssignedTo { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string? AssignedBy { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }

        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
