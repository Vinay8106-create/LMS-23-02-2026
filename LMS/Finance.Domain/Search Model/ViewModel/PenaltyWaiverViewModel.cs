

namespace Finance.Domain
{
    public class PenaltyWaiverViewModel
    {
        public long PenaltyWaiverId { get; set; }   // ✅ ADD THIS
        public string RequestRefNo { get; set; }
        public string MemberRefNo { get; set; }
        public DateTime? RequestedDate { get; set; }
        public decimal? WaiverAmount { get; set; }
        public int? StatusId { get; set; }
        public string StatusValue { get; set; }
        public string Status { get; set; }
    }

}
