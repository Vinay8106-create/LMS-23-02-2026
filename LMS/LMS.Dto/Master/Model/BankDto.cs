using Galaxy.Dto;

namespace LMS.Dto
{
    public class BankDto
    {
        public long Id { get; set; }
        public long? BankAddressId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string? SwiftCode { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();
    }
}

