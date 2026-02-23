using Galaxy.Domain.Models;
using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookStatusHistoryDto
    {
        public long Id { get; set; }
        public long DepositBookId { get; set; }
        public string StatusId { get; set; }
        public string StatusValue { get; set; }
        public string statusDescription { get; set; }
        public string? ChangedBy { get; set; }
        public User? ChangedByUser { get; set; }
        public DateTime ChangedDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class DepositBookStatusHistoriesDto
    {
        public List<DepositBookStatusHistoryDto> Items { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}
