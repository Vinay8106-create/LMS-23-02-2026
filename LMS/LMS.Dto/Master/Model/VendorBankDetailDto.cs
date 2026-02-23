using Galaxy.Dto;

namespace LMS.Dto
{
    public class VendorBankDetailDto
    {
        public long Id { get; set; }
        public long VendorId { get; set; }
        public long BankId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AccountNo { get; set; }
        public string AccountTypeValue { get; set; }
        public string? AccountDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();

        public BankDto Bank { get; set; } = new BankDto();
    }

    public class VendorBankDetailSectionDto
    {
        public List<VendorBankDetailDto>? Items { get; set; }
    }
}
