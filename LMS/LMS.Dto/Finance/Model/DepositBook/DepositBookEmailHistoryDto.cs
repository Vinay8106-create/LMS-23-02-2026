using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookEmailHistoryDto
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public Guid CommunicationTrackingId { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string statusDescription { get; set; }
        public string SentBy { get; set; }
        public DateTime? SentDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class DepositBookEmailHistoriesDto
    {
        public List<DepositBookEmailHistoryDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
