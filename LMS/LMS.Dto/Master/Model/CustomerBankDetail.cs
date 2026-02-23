using Galaxy.Dto;

namespace LMS.Dto
{
    public class CustomerBankDetailDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long BankId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AccountNo { get; set; }
        public int AccountTypeId { get; set; }
        public string AccountTypeValue { get; set; }
        public string AccountDescription { get; set; }
        public BankDto Bank { get; set; } = new BankDto();
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CustomerBankDetailSectionDto
    {
        //public List<BankInfoDto> Items { get; set; } = new List<BankInfoDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
