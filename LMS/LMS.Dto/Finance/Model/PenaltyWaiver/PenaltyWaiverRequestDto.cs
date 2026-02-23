using Galaxy.Domain.Models;

namespace LMS.Dto
{
    public class PenaltyWaiverRequestDto
    {
        public long Id { get; set; }
        public string PenaltyWaiverRequestRefNo { get; set; }
        public long CustomerId { get; set; }
        public string RequestedBy { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }
        public string StatusValue { get; set; }
        public string StatusDescription { get; set; }
        public long BranchId { get; set; }
        public virtual User? RequestedByUser { get; set; }
        public virtual User? ApprovedByUser { get; set; }
    }
}
