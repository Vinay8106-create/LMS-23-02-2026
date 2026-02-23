using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RemittanceAllocationBatchStatusHistory:BaseEntity
    {
        public long Id { get; set; }
        public long RemittanceAllocationBatchId { get; set; }
        public int? StatusId { get; set; } = 3012;
        public string? StatusValue { get; set; }
        //public virtual ConfigValue? Status { get; set; }
        public string? ChangedBy { get; set; }
        //public virtual User? ChangedByUser { get; set; }
        public DateTime? ChangedDate { get; set; }
        public virtual RemittanceAllocationBatch? RemittanceAllocationBatch { get; set; }
    }
}
