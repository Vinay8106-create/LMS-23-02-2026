using Finance.Domain;

namespace Finance.Interfaces
{
    public interface ICreditMemoAllocationService
    {
        Task UnAllocateAsync(CreditMemo creditMemo);
    }
}
