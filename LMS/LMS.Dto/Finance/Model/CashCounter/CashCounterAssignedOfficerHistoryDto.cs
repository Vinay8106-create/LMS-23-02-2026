using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterAssignedOfficerHistoryDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string? AssignedOfficer { get; set; }
        public string? AssignedOfficerFullName { get; set; }
        public string? AssignedBy { get; set; }
        public string? AssignedByFullName { get; set; }
        public DateTime? AssignedDate { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public int BranchId { get; set; }
        public string? BranchValue { get; set; }
        public string? BranchDescription { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }


    public class AssignedOfficerHistoryDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string AssignedOfficer { get; set; }
        public string? AssignedOfficerFullName { get; set; }
        public string AssignedBy { get; set; }
        public string? AssignedByFullName { get; set; }
        public DateTime AssignedDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string? CurrentAssignedOfficerOfficer { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CashCounterAssignedOfficerHistorySectionDto
    {
        public List<AssignedOfficerHistoryDto> Items { get; set; } = new List<AssignedOfficerHistoryDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}