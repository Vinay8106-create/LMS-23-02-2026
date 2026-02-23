namespace LMS.Dto
{
    public class RemittanceAllocationDto
    {
        public long Id { get; set; }
        public long? RemittanceAllocationBatchId { get; set; }
        public long FromRemittanceId { get; set; }
        public string? ToReferenceValue { get; set; }
        public string? ToReferenceValueDescription { get; set; }
        public long? MemberId { get; set; }
        public string? MemberName { get; set; }
        public long? ReferenceSourceId { get; set; }
        public decimal? RemittanceAmount { get; set; }
        public decimal? AllocatedAmount { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string? SourceRefNo { get; set; }
        public string? AllocationStatusValue { get; set; }
        public string? AllocationStatusDescription { get; set; }
    }

    public class RemittanceAllocations
    {
        public List<RemittanceAllocationDto> Items { get; set; } = new List<RemittanceAllocationDto>();
    }
}
