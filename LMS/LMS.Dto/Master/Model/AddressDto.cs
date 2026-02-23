using Galaxy.Dto;

namespace LMS.Dto
{
    public class AddressDto
    {
        public long Id { get; set; }
        public string Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
        public int ProvinceId { get; set; }
        public string? ProvinceValue { get; set; }
        public string? ProvinceDescription { get; set; }
        public int IsLandId { get; set; }
        public string? IsLandValue { get; set; }
        public string? IsLandDescription { get; set; }
        public int VillageId { get; set; }
        public string? VillageValue { get; set; }
        public string? VillageDescription { get; set; }
        public int LocationId { get; set; }
        public string? LocationValue { get; set; }
        public string? LocationDescription { get; set; }
        public int AreaId { get; set; }
        public string? AreaValue { get; set; }
        public string? AreaDescription { get; set; }
        public string? PostBoxNo { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();
    }

    public class AddressSectionDto
    {
        public List<AddressDto> Items { get; set; } = new List<AddressDto>();
    }

    public class Data
    {
        public string Value { get; set; }
    }
}