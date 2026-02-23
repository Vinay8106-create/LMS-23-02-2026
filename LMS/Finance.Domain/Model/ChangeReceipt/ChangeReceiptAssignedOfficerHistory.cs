using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeReceiptAssignedOfficerHistory : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public string? AssignedTo { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? AssignedBy { get; set; }
        public DateTime? AssignedDate { get; set; }
        public int? BranchId { get; set; }
        public string? BranchValue { get; set; }
        public virtual ConfigValue? Branch { get; set; }
        public decimal? TatInHours { get; set; }

        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
