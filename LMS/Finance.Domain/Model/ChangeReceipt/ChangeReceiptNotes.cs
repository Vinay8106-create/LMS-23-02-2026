using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeReceiptNotes : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public string? Notes { get; set; }
        public int StatusId { get; set; } 
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime? EnteredDate { get; set; }

        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
