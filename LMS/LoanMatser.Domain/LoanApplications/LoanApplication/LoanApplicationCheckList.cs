using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationCheckList : BaseEntity {
        public long Id { get; set; }
        public long? LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public int CheckListId { get; set; }
        public string CheckListValue { get; set; }
        public virtual ConfigValue? CheckListType { get; set; }
        public char IsMandatory { get; set; }
        public char? CheckedValue { get; set; }
        public string? CheckedBy { get; set; }
        public DateTime? CheckedDate { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual LoanApplicant? LoanApplicant { get; set; }

        public LoanApplicationCheckList() {
        }
        public LoanApplicationCheckList(LoanMasterCheckList loanMasterCheckList) {
            CheckListId = loanMasterCheckList.CheckListId;
            CheckListValue = loanMasterCheckList.CheckListValue!;
            IsMandatory = loanMasterCheckList.IsMandatory[0];
        }

    }
}
