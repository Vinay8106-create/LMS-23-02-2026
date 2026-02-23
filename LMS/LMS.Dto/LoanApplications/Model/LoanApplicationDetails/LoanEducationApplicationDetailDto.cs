using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanEducationApplicationDetailDto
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
        public string ApplicantRelationshipValue { get; set; }
        public string? ApplicantRelationshipDescription { get; set; }
        public string EducationalInstitutionValue { get; set; }
        public string? EducationalInstitutionDescription { get; set; }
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
        public string TermTypeValue { get; set; }
        public string? TermDescription { get; set; }
        public decimal? StudentAllowance { get; set; }
        public string? StudentNumber { get; set; }
        public string? StudentContactNumber { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
}