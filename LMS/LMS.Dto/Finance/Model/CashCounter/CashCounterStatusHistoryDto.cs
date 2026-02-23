using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterStatusHistoryDto
    {
        public long Id { get; set; }
        public long CasCounterId { get; set; }
        public int CashCounterStatusId { get; set; }
        public string CashCounterStatusValue { get; set; }
        public string? CashCounterStatusDescription { get; set; }
        public string ChangedBy { get; set; }
        public string? ChangedByUserFullName { get; set; }
        public DateTime ChangedDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}