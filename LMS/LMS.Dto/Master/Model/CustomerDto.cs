using Galaxy.Dto;

namespace LMS.Dto
{
    public class CustomerDto
    {
        public long Id { get; set; }
        public string? CustomerRefNo { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? DateOfBirth { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? SpouseName { get; set; }
        public string? BirthRegNo { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public string? TinNumber { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string GenderValue { get; set; }
        public string? GenderDescription { get; set; }
        public string MaritalStatusValue { get; set; }
        public string? MaritalStatusDescription { get; set; }
        public long? ResidentialAddressId { get; set; }
        public long? PermanentAddressId { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class CustomerSectionDto
    {
        public List<CustomerDto>? Items { get; set; }
    }

    public class CustomerAddressDto
    {
        public bool isResidential { get; set; }
        public long CustomerId { get; set; }
        public AddressDto Address { get; set; }
    }

    public class CustomerBankDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long BankId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AccountNo { get; set; }
        public string AccountTypeValue { get; set; }
        public string? AccountDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();
        public BankDto Bank { get; set; }
    }

    public class CustomerInfoDto
    {
        public long CustomerId { get; set; }
        public string CustomerNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string? CustomerName { get; set; }
        public string EmailId { get; set; }
        public string? CustomerAccNo { get; set; }
        public long? PermanentAddressId { get; set; }
    }

    public class CustomerBankSectionDto
    {
        public List<CustomerBankDto>? Items { get; set; }
    }

}

