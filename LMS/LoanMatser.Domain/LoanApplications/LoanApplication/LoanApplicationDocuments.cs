using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain
{
    public class LoanApplicationDocuments : BaseEntity
    {
        public long Id { get; set; }
        public long? LoanApplicationId { get; set; }
        public long? LoanApplicantId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeValue { get; set; }
        public virtual ConfigValue? DocumentType { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime? EnteredDate { get; set; }
        public long? DocumentId { get; set; }
        public char? IsMandatory { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual LoanApplicant? LoanApplicant { get; set; }
        public LoanApplicationDocuments()
        {

        }

        public LoanApplicationDocuments(LoanMasterDocument loanMasterDocument)
        {
            DocumentTypeId = loanMasterDocument.DocumentTypeId;
            DocumentTypeValue = loanMasterDocument.DocumentTypeValue!;
            IsMandatory = loanMasterDocument.IsMandatory[0];
        }
    }
}