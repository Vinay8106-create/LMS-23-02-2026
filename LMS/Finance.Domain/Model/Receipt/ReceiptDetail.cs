using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;

namespace Finance.Domain
{
    public class ReceiptDetail : BaseEntity
    {
        public long Id { get; set; }
        public long? ReceiptId { get; set; }
        public int? ReceiptModeId { get; set; }
        public string? ReceiptModeValue { get; set; }
        public virtual ConfigValue? ReceiptMode { get; set; }
        public decimal? ReceiptAmount { get; set; }
        public string? BankName { get; set; }
        public int? LocationId { get; set; } = CommonConstants.Location.Id;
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
        public long? CustomerId { get; set; }
        public decimal? ReceivedAmount { get; set; }

        public virtual Receipt? Receipt { get; set; }
    }
}
