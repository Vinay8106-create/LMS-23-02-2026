using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain
{
    public class LoanEligibilityCustomer : BaseEntity
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? EmailId { get; set; }
        public string? ContactNo { get; set; }


        public virtual Collection<LoanEligibilityCheck>? LoanEligibilityChecks { get; set; }
    }
}
