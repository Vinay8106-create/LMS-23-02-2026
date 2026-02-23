using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanBusinessApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int BusinessTypeId { get; set; } = LoanApplicationConstants.LoanBusinessApplicationDetail.BusinessTypeId;
        public string BusinessTypeValue { get; set; }
        public virtual ConfigValue? Business { get; set; }
        public int PurposeTypeId { get; set; } = LoanApplicationConstants.LoanBusinessApplicationDetail.PurposeTypeId;
        public string PurposeTypeValue { get; set; }
        public virtual ConfigValue? Purpose { get; set; }
        public decimal? DevelopmentCost { get; set; }
        public decimal? InfrastructureCost { get; set; }
        public decimal? TravelExpense { get; set; }
        public decimal? OtherExpense { get; set; }
        public string? OtherExpenseDescription { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}