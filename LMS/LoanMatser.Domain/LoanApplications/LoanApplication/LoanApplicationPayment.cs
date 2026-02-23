using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationPayment : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long LoanPaymentBankId { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal? DisbursedAmount { get; set; }
        public string? TransferRefNo { get; set; }
        public long? CompanyBankId { get; set; }
        public int PaymentModeId { get; set; }
        public string PaymentModeValue { get; set; }
        public virtual ConfigValue? PaymentMode { get; set; }
        public string? ChequeNo { get; set; }
        public DateTime? PaymentDate { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}