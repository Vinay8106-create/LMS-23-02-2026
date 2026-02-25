using Finance.Domain;

namespace Finance.Interfaces
{
    public interface IAllocationService
    {
        Task AllocateSourceToRemittanceAsync(long remittanceId, string SourceType, long SourceId);
        Task UnAllocateSourceToRemittanceAsync(long remittanceId, string SourceType, long SourceId);
        Task<decimal> GetTotalAllocatedAmountForRemittanceAsync(long remittanceId);

        // Newly Added
        Task UnAllocateAsync(CreditMemo creditMemo);
    }
}
