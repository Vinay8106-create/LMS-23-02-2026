using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class DepositBookNotes : BaseEntity
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; } 
        public string StatusValue { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public virtual ConfigValue? status { get; set; }
        public virtual User? EnteredUser { get; set; }
        public virtual DepositBook? depositBook { get; set; }

    }
}
