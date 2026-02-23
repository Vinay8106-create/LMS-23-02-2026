using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class Tax : BaseEntity
    {
        public long Id { get; set; }
        public int TaxCodeId { get; set; } 
        public string TaxCodeValue { get; set; }
        public string TaxName { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int StatusId { get; set; } 
        public string StatusValue { get; set; } 
        public decimal TaxPercentage { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public virtual ConfigValue? TaxCode { get; set; }
        public virtual Collection<TaxHistory>? TaxHistories { get; set; }
    }
}
