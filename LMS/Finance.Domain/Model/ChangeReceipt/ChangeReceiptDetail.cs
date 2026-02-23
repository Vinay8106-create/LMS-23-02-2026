using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeReceiptDetail : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public long? OriginalReceiptId { get; set; }
        public long? OriginalReceiptDetailId { get; set; }
        public int? ReceiptModeId { get; set; }
        public string? ReceiptModeValue { get; set; }
        public virtual ConfigValue? ReceiptMode { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public string? BankName { get; set; }
        public int? LocationId { get; set; }
        public string? LocationValue { get; set; }
        public virtual ConfigValue? Location { get; set; }
        public string? BankBranchCode { get; set; }
        public string? ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string? TransactionNumber { get; set; }
        public int? CardTypeId { get; set; }
        public string? CardTypeValue { get; set; }
        public virtual ConfigValue? CardType { get; set; }
        public int? ReceiptDetailStatusId { get; set; }
        public string? ReceiptDetailStatusValue { get; set; }
        public virtual ConfigValue? ReceiptDetailStatus { get; set; }
        public decimal? ChequeBounceCharge { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public long? CustomerId { get; set; }

        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
