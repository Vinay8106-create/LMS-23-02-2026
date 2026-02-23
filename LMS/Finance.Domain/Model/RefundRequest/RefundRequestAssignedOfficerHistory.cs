using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestAssignedOfficerHistory : BaseEntity
    {
        public long Id { get; set; }
        public long RefundRequestId { get; set; }
        public string AssignedTo { get; set; }
        public int RefundRequestStatusId { get; set; }
        public string RefundRequestStatusValue { get; set; }
        public string AssignedBy { get; set; }
        public DateTime AssignedDate { get; set; }
        public int BranchId { get; set; }
        public string BranchValue { get; set; }
        public decimal? TatInHours { get; set; }
        public virtual RefundRequest? RefundRequest { get; set; }
        public virtual ConfigValue? RefundRequestStatus { get; set; }
        public virtual ConfigValue? Branch { get; set; }
        public virtual User? AssignedByUser { get; set; }
        public virtual User? AssignedToUser { get; set; }

    }

}
