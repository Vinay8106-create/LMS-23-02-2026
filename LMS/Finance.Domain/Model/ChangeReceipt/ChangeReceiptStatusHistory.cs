using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeReceiptStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public int StatusId { get; set; } 
        public string? StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ChangedDate { get; set; }
        public decimal? TatInHours { get; set; }

        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
