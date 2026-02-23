using Galaxy.Domain.Models;

namespace Master.Domain
{
    public class CustomerBankDetail : BaseEntity
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long BankId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AccountNo { get; set; }
        public int AccountTypeId { get; set; }
        public string AccountTypeValue { get; set; }
        public virtual ConfigValue? Account { get; set; }

        public virtual Customer? Customer { get; set; }
        public virtual Bank? Bank { get; set; }
    }
}
