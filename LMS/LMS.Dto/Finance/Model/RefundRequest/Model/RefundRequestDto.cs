using Galaxy.Dto;

namespace LMS.Dto
{
    public class RefundRequestDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long OrganizationId { get; set; }
        public string? RefundRequestRefNo { get; set; }
        public string? CustomerRefNo { get; set; }
        public string? OrganizationNo { get; set; }
        public string? CustomerName { get; set; }
        public string? OrganizationName { get; set; }
        public DateTime RequestedDate { get; set; }
        public string? RequestedBy { get; set; }
        public decimal TotalRefundAmount { get; set; }
        public int RefundRequestStatusId { get; set; }
        public string? RefundRequestStatusValue { get; set; }
        public int RefundCurrencyId { get; set; }
        public string? RefundCurrencyValue { get; set; }
        public string? RequestedUser { get; set; }
        public string? RefundRequestStatusDescription { get; set; }
        public string? RefundCurrencyDescription { get; set; }
        public int RefundRequestTypeId { get; set; }
        public string? RefundRequestTypeValue { get; set; }
        public string? RefundRequestTypeDescription { get; set; }
        public string? AssignedUser { get; set; }
        public bool? IsCustomer { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }

    public class RefundRequestSectionDto
    {
        public List<RefundRequestDto> Items { get; set; } = new List<RefundRequestDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
