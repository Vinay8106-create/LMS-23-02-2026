
using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptMessageDto
    {
        public long Id { get; set; }
        public long ReceiptId { get; set; }
        public string? Message { get; set; }
        public int? MessageNo { get; set; }
        public string? IgnoreWarning { get; set; }
    }
    public class ReceiptMessages
    {
        public List<ReceiptMessageDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
