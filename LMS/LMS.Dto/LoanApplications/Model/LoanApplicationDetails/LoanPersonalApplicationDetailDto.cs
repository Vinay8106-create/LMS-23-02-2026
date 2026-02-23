using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanPersonalApplicationDetailDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string RequiredForValue { get; set; }
        public string? RequiredForDescription { get; set; }
        public string PurposeTypeValue { get; set; }
        public string? PurposeDescription { get; set; }
        public decimal RequiredAmount { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
}