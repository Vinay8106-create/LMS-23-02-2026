using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain
{
    public class LoanAgricultureApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string LoanAddress { get; set; }
        public decimal AgricultureLandArea { get; set; }
        public string CultivatedCropName { get; set; }
        public decimal TotalLandValue { get; set; }
        public decimal TotalHarvestValue { get; set; }
        public decimal TotalLandCost { get; set; }
        public decimal TotalHarvestExpense { get; set; }
        public decimal? MachineryExpense { get; set; }
        public decimal? LabourCost { get; set; }
        public decimal? OtherExpense { get; set; }
        public string? OtherExpenseDescription { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}