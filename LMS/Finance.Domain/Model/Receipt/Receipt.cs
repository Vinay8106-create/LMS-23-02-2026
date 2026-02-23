using Galaxy.Domain.Models;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class Receipt : BaseEntity
    {
        public long Id { get; set; }
        public string? ReceiptRefNo { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public int ReceiptStatusId { get; set; } = FinanceConstants.Receipt.Status.Id;
        public string ReceiptStatusValue { get; set; }
        public virtual ConfigValue? ReceiptStatus { get; set; }
        public string? ReceivedFrom { get; set; }
        public DateOnly? ReceivedDate { get; set; }
        public long? ReversalRequestId { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public int ReceiptCurrencyId { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public virtual ConfigValue? ReceiptCurrency { get; set; }
        public string? Narration { get; set; }
        public long CustomerId { get; set; }
        public string CustomerNo { get; set; }   // CustomerNo
        public string CustomerName { get; set; }
        public virtual Collection<ReceiptDetail>? ReceiptDetails { get; set; }
        public virtual Collection<ReceiptStatusHistory>? ReceiptStatusHistories { get; set; }
        public virtual Collection<Remittance> Remittances { get; set; }

    }
}
