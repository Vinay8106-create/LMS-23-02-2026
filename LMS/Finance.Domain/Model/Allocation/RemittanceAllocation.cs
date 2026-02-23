using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RemittanceAllocation :BaseEntity
    {
        public long Id { get; set; }
        public long? RemittanceAllocationBatchId { get; set; }
        public long FromRemittanceId { get; set; }
        public int ToReferenceId { get; set; } 
        public string? ToReferenceValue { get; set; }
        public virtual ConfigValue? ToReference { get; set; }
        public long? ReferenceSourceId { get; set; }
        public decimal? AllocatedAmount { get; set; }
        public DateTime? AllocationDate { get; set; }
        public virtual RemittanceAllocationBatch? RemittanceAllocationBatch { get; set; }
    }


}
