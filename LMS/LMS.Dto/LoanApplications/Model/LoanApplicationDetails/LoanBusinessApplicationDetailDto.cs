using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanBusinessApplicationDetailDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string BusinessTypeValue { get; set; }
        public string? BusinessDescription { get; set; }
        public string PurposeTypeValue { get; set; }
        public string? PurposeDescription { get; set; }
        public decimal? DevelopmentCost { get; set; }
        public decimal? InfrastructureCost { get; set; }
        public decimal? TravelExpense { get; set; }
        public decimal? OtherExpense { get; set; }
        public string? OtherExpenseDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
}