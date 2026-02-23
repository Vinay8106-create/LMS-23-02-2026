using Galaxy.Dto;

namespace LMS.Dto.LoanApplications.Model.LoanApplicant
{
    public class LoanApplicantDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? BirthRegNo { get; set; }
        public string? Tin { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? GenderId { get; set; }
        public string? GenderValue { get; set; }
        public string? GenderDescription { get; set; }
        public int? MaritalStatusId { get; set; }
        public string? MaritalStatusValue { get; set; }
        public string? MaritalStatusDescription { get; set; }
        public string? ContactNo { get; set; }
        public string? AlternateContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? SpouseName { get; set; }
        public int? NoOfChildren { get; set; }
        public int? NoOfDependent { get; set; }
        public int? CurrentResidenceId { get; set; }
        public string? CurrentResidenceValue { get; set; }
        public string? CurrentResidenceDescription { get; set; }
        public int? NoOfYearsAtCurrentResidence { get; set; }
        public long? ResidentialAddressId { get; set; }
        public long? PermanentAddressId { get; set; }
        public string? CustomerRefNo { get; set; }
        public char IsPrimaryApplicant { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal RecommendedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal DisbursedAmount { get; set; }
        public char? ApplicantAdd { get; set; }
        public char? ApplicantRemove { get; set; }
        public char? OldOrNew { get; set; }
        public char? IsSecureLoan { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
    public class LoanApplicantWithAddressDto : LoanApplicantDto
    {
        public AddressDto Address { get; set; } = new AddressDto();
    }

    public class LoanApplicantSectionDto
    {
        public List<LoanApplicantWithAddressDto>? Items { get; set; }
    }

}