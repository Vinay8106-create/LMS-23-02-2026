using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanMedicalApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string PatientFirstName { get; set; }
        public string? PatientMiddleName { get; set; }
        public string PatientLastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? BirthRegNo { get; set; }
        public string? NationalId { get; set; }
        public string? PassportNo { get; set; }
        public int ApplicantRelationshipId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicantRelationshipId;
        public string ApplicantRelationshipValue { get; set; }
        public virtual ConfigValue? ApplicantRelationship { get; set; }
        public int MedicalInstituteId { get; set; } = LoanApplicationConstants.LoanMedicalApplicationDetail.MedicalInstituteId;
        public string MedicalInstituteValue { get; set; }
        public virtual ConfigValue? MedicalInstitute { get; set; }
        public int LoanPurposeTypeId { get; set; } = LoanApplicationConstants.LoanMedicalApplicationDetail.LoanPurposeTypeId;
        public string LoanPurposeTypeValue { get; set; }
        public virtual ConfigValue? LoanPurpose { get; set; }
        public decimal? PreOperationCost { get; set; }
        public decimal? OperationCost { get; set; }
        public decimal? PostOperationCost { get; set; }
        public decimal? TravelCost { get; set; }
        public decimal? IncidentalCost { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}