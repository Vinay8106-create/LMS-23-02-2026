using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanVehicleApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int LoanPurposeTypeId { get; set; } = LoanApplicationConstants.LoanVehicleApplicationDetail.LoanPurposeTypeId;
        public string LoanPurposeTypeValue { get; set; }
        public virtual ConfigValue? LoanPurpose { get; set; }
        public int VehicleTypeId { get; set; } = LoanApplicationConstants.LoanVehicleApplicationDetail.VehicleTypeId;
        public string VehicleTypeValue { get; set; }
        public virtual ConfigValue? Vehicle { get; set; }
        public string? VehicleManufacturerName { get; set; }
        public string? VehicleMakeName { get; set; }
        public string? VehicleModelName { get; set; }
        public string? VehicleVariantName { get; set; }
        public DateTime? ManufacturedDate { get; set; }
        public int VehicleCategoryId { get; set; } = LoanApplicationConstants.LoanVehicleApplicationDetail.VehicleCategoryId;
        public string VehicleCategoryValue { get; set; }
        public virtual ConfigValue? VehicleCategory { get; set; }
        public string ChassisNo { get; set; }
        public string DealerName { get; set; }
        public string DealerCode { get; set; }
        public decimal VehicleCost { get; set; }
        public decimal? InsuranceCost { get; set; }
        public decimal? RoadTax { get; set; }
        public decimal? AccessoriesCost { get; set; }
        public decimal? OtherCost { get; set; }
        public decimal? OtherCostReason { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}