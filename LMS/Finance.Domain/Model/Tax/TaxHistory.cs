using Galaxy.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Domain
{
    public class TaxHistory : BaseEntity
    {
        public long Id { get; set; }
        public long TaxId { get; set; }
        public DateOnly? EffectiveDate { get; set; }
        public decimal TaxPercentage { get; set; }
        public string PreparedBy { get; set; }
        public DateTime PreparedDate { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public virtual User? PreparedByUser { get; set; }
        public virtual User? ApprovedByUser { get; set; }
        public virtual Tax Tax { get; set; }
    }
}
