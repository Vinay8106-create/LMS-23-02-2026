using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finance.Domain
{
    public class DepositBookChequeDetail : BaseEntity
    {
        public DepositBookChequeDetail()
        {

        }
        public DepositBookChequeDetail(ReceiptDetail receiptDetail)
        {
            ReceiptDetailId = receiptDetail.Id;
            ChequeAmount = receiptDetail.ReceiptAmount ?? 0;
            CollectedByFinance = CommonConstants.No;
            IsOpeningCheque = CommonConstants.No;
            LocationValue = receiptDetail.LocationValue;
            IssuedBankName = receiptDetail.BankName;
            BranchCode = receiptDetail.BankBranchCode;
            ChequeNo = receiptDetail.ChequeNumber;
            IssuedDate = receiptDetail.ChequeDate ?? DateTime.UtcNow;
        }
        public long Id { get; set; }
        public long DepositBookSummaryId { get; set; }
        public string ChequeNo { get; set; }
        public decimal ChequeAmount { get; set; }
        public DateTime IssuedDate { get; set; }
        public string IssuedBankName { get; set; } 
        public int LocationId { get; set; } = CommonConstants.Location.Id;
        public string? LocationValue { get; set; }
        public string? BranchCode { get; set; } 
        public string IsOpeningCheque { get; set; }
        public string CollectedByFinance { get; set; }
        public long? ReceiptDetailId { get; set; }
        [NotMapped]
        public string? currencyValue { get; set; }
        public virtual DepositBookSummary? depositBookSummary { get; set; }
        public virtual ConfigValue? Location { get; set; }
    }
}
