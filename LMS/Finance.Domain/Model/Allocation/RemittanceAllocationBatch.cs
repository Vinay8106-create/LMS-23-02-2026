using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class RemittanceAllocationBatch :BaseEntity
    {
        public long Id { get; set; }
        public string BatchRefNo { get; set; } 
        public DateTime? BatchRunDate { get; set; }
        public int statusId { get; set; } = 3012;
        public string? StatusValue { get; set; } 
        //public virtual ConfigValue? Status { get; set; }
        public int ModeId { get; set; } = 3013; 
        public string? ModeValue { get; set; }
        //public virtual ConfigValue? Mode { get; set; }
        public virtual Collection<RemittanceAllocationBatchStatusHistory>? remittanceAllocationBatchStatusHistory { get; set; }
        public virtual Collection<RemittanceAllocationBatchMessage> remittanceAllocationBatchMessages { get; set; }
        public virtual Collection<RemittanceAllocation> RemittanceAllocations { get; set; }
    }
}
