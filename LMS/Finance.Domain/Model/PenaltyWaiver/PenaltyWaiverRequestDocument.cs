using Galaxy.Domain.Models;
using System;

namespace Finance.Domain
{
    public class PenaltyWaiverRequestDocument : BaseEntity
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public long DocumentId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeValue { get; set; }
        public string? IsMandatory { get; set; }
        public virtual ConfigValue? DocumentType { get; set; }

        // Optional: Navigation property for EF Core
        public virtual PenaltyWaiverRequest PenaltyWaiverRequest { get; set; }
    }
}
