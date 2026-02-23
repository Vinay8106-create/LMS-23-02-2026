
using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptReversalDto
    {
        public long Id { get; set; }
        public string? StatusDescription { get; set; }
        public string? ReversedByUserFullName { get; set; }
        public DateTime? ReversedDate { get; set; }
    }
    public class ReceiptReversals
    {
        public List<ReceiptReversalDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
