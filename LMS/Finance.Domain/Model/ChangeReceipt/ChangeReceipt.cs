using Galaxy.Domain.Models;
using System.Collections.ObjectModel;
namespace Finance.Domain
{
    public class ChangeReceipt : BaseEntity
    {
        public long Id { get; set; }
        public string? ChangeReceiptRefNo { get; set; }
        public long? OriginalReceiptId { get; set; }
        public string? OriginalReceiptTransactionNo { get; set; }
        public long? CashCounterDepositBookId { get; set; }
        public DateOnly? ReceiptDate { get; set; }
        public int ChangeReceiptStatusId { get; set; }
        public string? ChangeReceiptStatusValue { get; set; }
        public virtual ConfigValue? ChangeReceiptStatus { get; set; }
        public string? ReceiptReceivedFrom { get; set; }
        public DateOnly? ReceiptReceivedDate { get; set; }
        public long? ReversalRequestId { get; set; }
        public long CustomerId { get; set; }
        public decimal? TotalReceiptAmount { get; set; }
        public int ReceiptCurrencyId { get; set; }
        public string? ReceiptCurrencyValue { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNo { get; set; }
        public virtual ConfigValue? ReceiptCurrency { get; set; }
        public int? LegacyReceiptNum { get; set; }
        public string? Narration { get; set; }


        public virtual Collection<ChangeReceiptDetail>? ChangeReceiptDetails { get; set; }
        public virtual Collection<ChangeRemittance>? ChangeRemittances { get; set; }
        public virtual Collection<ChangeReceiptNotes>? ChangeReceiptNotes { get; set; }
        public virtual Collection<ChangeReceiptAssignedOfficerHistory>? ChangeReceiptAssignedOfficerHistories { get; set; }
        public virtual Collection<ChangeReceiptStatusHistory>? ChangeReceiptStatusHistories { get; set; }
        public virtual Collection<ChangeReceiptEmailHistory>? ChangeReceiptEmailHistories { get; set; }
    }
}

