using Galaxy.Dto;

namespace LMS.Dto
{
    public class VendorDto
    {
        public long Id { get; set; }
        public long AddressId { get; set; }
        public string? VendorRefNo { get; set; }
        public string VendorName { get; set; }
        public string ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? Website { get; set; }
        public string TinNumber { get; set; }
        public string VendorTypeValue { get; set; }
        public string? VendorTypeDescription { get; set; }
        public string VendorSubTypeValue { get; set; }
        public string? VendorSubTypeDescription { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();
        public AddressDto Address { get; set; } = new AddressDto();
    }
}
