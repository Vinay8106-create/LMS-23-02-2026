using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain
{
    public class LoanApplicationProgressivePayment : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public long? VendorId { get; set; }
        public long? BankAccountId { get; set; }
        public decimal ApprovedAmount { get; set; }
        public int PaymentModeId { get; set; }
        public string PaymentModeValue { get; set; }
        public virtual ConfigValue? PaymentMode { get; set; }
        public string PayeeName { get; set; }
        public long? PayeeAddressId { get; set; }
        public string? PaymentDescription { get; set; }
        public int? AccountTypeId { get; set; }
        public string? AccountTypeValue { get; set; }
        public virtual ConfigValue? AccountType { get; set; }
        public string? BankCode { get; set; }
        public string? SwiftCode { get; set; }
        public long? BankId { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNo { get; set; }
        public int? LegSno { get; set; }
        public long? LoanEducationApplicationDetailid { get; set; }
        public int? CurrencyTypeId { get; set; }
        public string? CurrencyTypeValue { get; set; }
        public virtual ConfigValue? CurrencyType { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal? ReportingCurrencyAmount { get; set; }


        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual LoanApplicant? LoanApplicant { get; set; }
    }
}