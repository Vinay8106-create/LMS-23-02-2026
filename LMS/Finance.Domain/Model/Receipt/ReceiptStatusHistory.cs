using Galaxy.Domain.Models;
using LMS.Constants;

namespace Finance.Domain
{
    public class ReceiptStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long? ReceiptId { get; set; }
        public int ReceiptStatusId { get; set; } = FinanceConstants.Receipt.Status.Id;
        public string? ReceiptStatusValue { get; set; }
        public virtual ConfigValue? ReceiptStatus { get; set; }
        public string? ChangedBy { get; set; }
        public virtual User? ChangedByUserFullName { get; set; }
        public DateTime? ChangedDate { get; set; }
        public virtual Receipt? Receipt { get; set; }
    }
}
