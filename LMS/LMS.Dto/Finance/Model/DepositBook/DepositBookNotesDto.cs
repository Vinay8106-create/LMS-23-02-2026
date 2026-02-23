using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookNotesDto
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string statusDescription { get; set; }
        public string EnteredBy { get; set; }
        public DateTime EnteredDate { get; set; }
        public int Version { get; set; }
        public DDL ddl { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class DepositBookNotessDto
    {
        public List<DepositBookNotesDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
