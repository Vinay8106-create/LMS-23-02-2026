using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanVehicleApplicationDetailDto
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string LoanPurposeTypeValue { get; set; }
        public string? LoanPurposeDescription { get; set; }
        public string VehicleTypeValue { get; set; }
        public string? VehicleDescription { get; set; }
        public string? VehicleManufacturerName { get; set; }
        public string? VehicleMakeName { get; set; }
        public string? VehicleModelName { get; set; }
        public string? VehicleVariantName { get; set; }
        public DateTime? ManufacturedDate { get; set; }
        public string VehicleCategoryValue { get; set; }
        public string? VehicleCategoryDescription { get; set; }
        public string ChassisNo { get; set; }
        public string DealerName { get; set; }
        public string DealerCode { get; set; }
        public decimal VehicleCost { get; set; }
        public decimal? InsuranceCost { get; set; }
        public decimal? RoadTax { get; set; }
        public decimal? AccessoriesCost { get; set; }
        public decimal? OtherCost { get; set; }
        public decimal? OtherCostReason { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }
}