using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanEducationApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string StudentFirstName { get; set; }
        public string? StudentMiddleName { get; set; }
        public string StudentLastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? BirthRegNo { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public string Address { get; set; }
        public int ApplicantRelationshipId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicantRelationshipId;
        public string ApplicantRelationshipValue { get; set; }
        public virtual ConfigValue? ApplicantRelationship { get; set; }
        public int EducationalInstitutionId { get; set; } = LoanApplicationConstants.LoanEducationApplicationDetail.EducationalInstitutionId;
        public string EducationalInstitutionValue { get; set; }
        public virtual ConfigValue? EducationalInstitution { get; set; }
        public string InstituteContactPersonName { get; set; }
        public string? InstituteContactPersonPhoneNo { get; set; }
        public string? InstituteContactPersonEmail { get; set; }
        public string EducationalInstitutionCourseName { get; set; }
        public int NoOfYears { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MoratoriumPeriodYear { get; set; }
        public int MoratoriumPeriodMonth { get; set; }
        public int MoratoriumPeriodDay { get; set; }
        public decimal TermFee { get; set; }
        public decimal? AccommodationFee { get; set; }
        public decimal? BookEquipmentFee { get; set; }
        public decimal? TravelExpense { get; set; }
        public decimal? OtherExpense { get; set; }
        public string? OtherExpenseDescription { get; set; }
        public int TermTypeId { get; set; } = LoanApplicationConstants.LoanEducationApplicationDetail.TermTypeId;
        public string TermTypeValue { get; set; }
        public virtual ConfigValue? Term { get; set; }
        public decimal? StudentAllowance { get; set; }
        public string? StudentNumber { get; set; }
        public string? StudentContactNumber { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}