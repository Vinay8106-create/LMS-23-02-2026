using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptPrintHistoryDto
    {
        public long Id { get; set; }
        public long ReceiptId { get; set; }
        public string? StatusDescription { get; set; }
        public string? StatusValue { get; set; }
        public string? PrintedByUserFullName { get; set; }
        public int? TotalCopy { get; set; }
    }
    public class ReceiptPrintHistories
    {
        public List<ReceiptPrintHistoryDto>? Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
