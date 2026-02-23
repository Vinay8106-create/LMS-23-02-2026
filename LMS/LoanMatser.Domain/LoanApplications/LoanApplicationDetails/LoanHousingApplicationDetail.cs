using Galaxy.Domain.Models;
using LMS.Constants;
namespace LoanMasterModule.Domain
{
    public class LoanHousingApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int AssistanceTypeId { get; set; } = LoanApplicationConstants.LoanHousingApplicationDetail.AssistanceTypeId;
        public string AssistanceTypeValue { get; set; }
        public virtual ConfigValue? Assistance { get; set; }
        public int LoanPurposeTypeId { get; set; } = LoanApplicationConstants.LoanHousingApplicationDetail.LoanPurposeTypeId;
        public string LoanPurposeTypeValue { get; set; }
        public virtual ConfigValue? LoanPurpose { get; set; }
        public string PropertyAddress { get; set; }
        public decimal LandCost { get; set; }
        public decimal? ConstructionCost { get; set; }
        public decimal? IncidentCost { get; set; }
        public decimal? OtherCost { get; set; }
        public decimal? TotalRequiredCost { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}
