using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMasterDocument : BaseEntity
    {
        public long Id { get; set; }
        public long LoanMasterId { get; set; }
        public int LoanApplicationTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.ApplicationTypeId;
        public string? LoanApplicationTypeValue { get; set; }
        public virtual ConfigValue? LoanApplicationType { get; set; }
        public int DocumentTypeId { get; set; } = LoanMasterConstants.LoanMasterDraft.DocumentTypeId;
        public string? DocumentTypeValue { get; set; }
        public virtual ConfigValue? DocumentType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string? IsMandatory { get; set; }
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
        public LoanMasterDocument()
        {
        }
        public LoanMasterDocument(LoanMasterDocumentDraft loanMasterDocumentDraft)
        {
            LoanApplicationTypeId = loanMasterDocumentDraft.LoanApplicationTypeId;
            LoanApplicationTypeValue = loanMasterDocumentDraft.LoanApplicationTypeValue;
            DocumentTypeId = loanMasterDocumentDraft.DocumentTypeId;
            DocumentTypeValue = loanMasterDocumentDraft.DocumentTypeValue;
            EffectiveDate = loanMasterDocumentDraft.EffectiveDate;
            IsMandatory = loanMasterDocumentDraft.IsMandatory;
            StatusId = loanMasterDocumentDraft.StatusId;
            StatusValue = loanMasterDocumentDraft.StatusValue;
            LoanApplicationSubTypeId = loanMasterDocumentDraft.LoanApplicationSubTypeId;
            LoanApplicationSubTypeValue = loanMasterDocumentDraft.LoanApplicationSubTypeValue;
            MemberTypeId = loanMasterDocumentDraft.MemberTypeId;
            MemberTypeValue  = loanMasterDocumentDraft.MemberTypeValue;
        }
    }
}
