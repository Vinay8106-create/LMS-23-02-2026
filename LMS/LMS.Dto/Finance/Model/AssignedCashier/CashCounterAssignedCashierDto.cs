using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterCashierDto
    {
        public readonly string? StatusCode;

        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string AssignedTo { get; set; }
        public string AssignedToFullName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
        public bool IsReloadCashierHistory { get; set; }
    }
    public class CashCounterCashiers
    {
        public List<CashCounterCashierDto> Items { get; set; } = new List<CashCounterCashierDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CashCounterAssignedCashiers
    {
        public List<AssignedCashiresDto> Items { get; set; } = new List<AssignedCashiresDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }


    public class AssignedCashiresDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string CashierName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}