using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterNotesDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string EnteredBy { get; set; }
        public string? EnteredByUserFullName { get; set; }
        public DateTime EnteredDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}