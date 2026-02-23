using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationDisbursementBank : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public long? MBankId { get; set; }
        public string? AccountNo { get; set; }
        public int AccountTypeId { get; set; }
        public string? AccountTypeValue { get; set; }
        public virtual ConfigValue? AccountType { get; set; }
        public string? NameInBank { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal LoanAmountPercentage { get; set; }
        public decimal DisbursedAmount { get; set; }
        public int PaymentModeId { get; set; }
        public string? PaymentModeValue { get; set; }
        public virtual ConfigValue? PaymentMode { get; set; }
        public int LoanPaymentStatusId { get; set; }
        public string? LoanPaymentStatusValue { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual LoanApplicant? LoanApplicant { get; set; }
    }
}