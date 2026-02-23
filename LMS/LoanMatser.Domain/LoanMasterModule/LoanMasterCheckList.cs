using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterCheckList : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
        public int CheckListId { get; set; } = LoanMasterConstants.LoanMasterDraft.CheckListId;
        public string? CheckListValue { get; set; }
        public virtual ConfigValue? CheckListType { get; set; }
        public string? IsMandatory { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int StatusId { get; set; } = LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId;
        public string? StatusValue { get; set; }
        public virtual ConfigValue? StatusType { get; set; }
        public int? LoanApplicationSubTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationSubTypeId;
        public string? LoanApplicationSubTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationSubType { get; set; }
        public int? MemberTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.MemberTypeId;
        public string? MemberTypeValue { get; set; }
        public virtual ConfigValue? MemberType { get; set; }

        public virtual LoanMaster? LoanMaster { get; set; }

        public LoanMasterCheckList()
        {
        }
        public LoanMasterCheckList(LoanMasterCheckListDraft loanMasterCheckListDraft)
        {
            LoanApplicationTypeId = loanMasterCheckListDraft.LoanApplicationTypeId;
            LoanApplicationTypeValue = loanMasterCheckListDraft.LoanApplicationTypeValue;
            CheckListId = loanMasterCheckListDraft.CheckListId;
            CheckListValue = loanMasterCheckListDraft.CheckListValue;
            IsMandatory = loanMasterCheckListDraft.IsMandatory;
            EffectiveDate = loanMasterCheckListDraft.EffectiveDate;
            StatusId = loanMasterCheckListDraft.StatusId;
            StatusValue = loanMasterCheckListDraft.StatusValue;
            LoanApplicationSubTypeId = loanMasterCheckListDraft.LoanApplicationSubTypeId;
            LoanApplicationSubTypeValue = loanMasterCheckListDraft.LoanApplicationSubTypeValue;
            MemberTypeId = loanMasterCheckListDraft.MemberTypeId;
            MemberTypeValue = loanMasterCheckListDraft.MemberTypeValue;
        }
    }
}
