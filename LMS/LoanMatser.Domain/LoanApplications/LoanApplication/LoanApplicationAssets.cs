using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationAssets : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public decimal? HousePropertyAmount { get; set; }
        public decimal? MotorVehiclesAmount { get; set; }
        public decimal? FurnitureHouseholdAmount { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}