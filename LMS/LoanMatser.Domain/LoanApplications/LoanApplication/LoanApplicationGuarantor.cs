using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationGuarantor : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string GuarantorName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? BirthRegNo { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public int ApplicantRelationshipId { get; set; }
        public string ApplicantRelationshipValue { get; set; }
        public virtual ConfigValue? ApplicationRelationship { get; set; }
        public string EmailId { get; set; }
        public string ContactNo { get; set; }
        public decimal NetWorth { get; set; }
        public string? OtherRelationshipDescription { get; set; }
        public decimal GuaranteedAmount { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }

    }
}