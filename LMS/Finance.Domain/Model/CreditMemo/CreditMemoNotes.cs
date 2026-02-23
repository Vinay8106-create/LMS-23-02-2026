using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class CreditMemoNotes : BaseEntity
    {
        public long Id { get; set; }
        public long CreditMemoId { get; set; }
        public string Notes { get; set; }
        public int CreditMemoStatusId { get; set; } = FinanceConstants.CreditMemoConstant.Status.Id;
        public string CreditMemoStatusValue { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public virtual ConfigValue? CreditMemoStatus { get; set; }
        public virtual User? Entereduser { get; set; }
        public virtual CreditMemo? CreditMemo { get; set; }
    }
}
