using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class CreditMemoStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long CreditMemoId { get; set; }
        public int CreditMemoStatusId { get; set; } = FinanceConstants.CreditMemoConstant.Status.Id;
        public string CreditMemoStatusValue { get; set; }
        public string ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
        public decimal? TatInHours { get; set; }
        public virtual CreditMemo? CreditMemo { get; set; }
        public virtual ConfigValue? CreditMemoStatus { get; set; }
        public virtual User? ChangedUser { get; set; }
    }
}
