using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class DepositBookStatusHistory : BaseEntity
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? ChangedBy { get; set; }
        public virtual User? ChangedByUser { get; set; }
        public DateTime ChangedDate { get; set; }
        public virtual ConfigValue? status { get; set; }
        public virtual DepositBook? depositBook {  get; set; }

    }
}
