using Galaxy.Dto;

namespace LMS.Dto
{
    public class VendorContactDto
    {
        public long Id { get; set; }
        public long VendorId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string? EmailId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string DesignationValue { get; set; }
        public string? DesignationDescription { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public int Version { get; set; }
        public AppMessage? Msg { get; set; } = new AppMessage();
    }

    public class VendorContactSectionDto
    {
        public List<VendorContactDto>? Items { get; set; }
    }
}
