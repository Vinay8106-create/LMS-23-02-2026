using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptEmailHistoryDto
    {
        public long Id { get; set; }
        public long ReceiptId { get; set; }
        public Guid CommunicationTrackingId { get; set; }
        public string? StatusDescription { get; set; }
        public string? StatusValue { get; set; }
        public string? SenderEmail { get; set; }
        public string? RecipientEmail { get; set; }
        public string? SentByUserFullName { get; set; }
        public DateTime? SentDate { get; set; }
    }
    public class ReceiptEmailHistories
    {
        public List<ReceiptEmailHistoryDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
