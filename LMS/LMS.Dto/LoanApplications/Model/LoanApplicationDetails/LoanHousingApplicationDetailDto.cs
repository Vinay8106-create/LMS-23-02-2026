using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanHousingApplicationDetailDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int AssistanceTypeId { get; set; }
        public string AssistanceTypeValue { get; set; }
        public string? AssistanceDescription { get; set; }
        public int LoanPurposeTypeId { get; set; }
        public string LoanPurposeTypeValue { get; set; }
        public string? LoanPurposeDescription { get; set; }
        public string PropertyAddress { get; set; }
        public decimal LandCost { get; set; }
        public decimal? ConstructionCost { get; set; }
        public decimal? IncidentCost { get; set; }
        public decimal? OtherCost { get; set; }
        public decimal? TotalRequiredCost { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
}