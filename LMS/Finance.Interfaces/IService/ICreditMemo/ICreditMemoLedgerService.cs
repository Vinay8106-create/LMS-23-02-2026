using Finance.Domain;

namespace Finance.Interfaces
{
    public interface ICreditMemoLedgerService
    {
        Task PostLedgerAsync(CreditMemo creditMemo);
        Task ReverseLedgerAsync(CreditMemo creditMemo);
    }
}
