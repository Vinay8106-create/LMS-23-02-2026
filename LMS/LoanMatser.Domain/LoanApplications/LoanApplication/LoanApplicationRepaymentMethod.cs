using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationRepaymentMethod : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int RepaymentModeId { get; set; }
        public string RepaymentModeValue { get; set; }
        public virtual ConfigValue? RepaymentMode { get; set; }
        public decimal DeductionAmount { get; set; }
        public int PreferredDeductionDay { get; set; }
        public long? MBankId { get; set; }
        public string? AccountNo { get; set; }
        public int? AccountTypeId { get; set; }
        public string? AccountTypeValue { get; set; }
        public virtual ConfigValue? Account { get; set; }
        public string? NameInBank { get; set; }
        public char MemberConsent { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}