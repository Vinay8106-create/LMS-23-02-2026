using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterAssignedCashierHistoryDto
    {
        public long Id { get; set; }
        public long CashCounterAssignedCashierId { get; set; }
        public string AssignedTo { get; set; }
        public string? AssignedToFullName { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        public string ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class CashCounterCashierHistorySectionDto
    {
        public List<CashCounterAssignedCashierHistoryDto> Items { get; set; } = new List<CashCounterAssignedCashierHistoryDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}