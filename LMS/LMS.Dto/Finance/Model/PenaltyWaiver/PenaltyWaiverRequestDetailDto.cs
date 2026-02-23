namespace LMS.Dto.Finance.Model.PenaltyWaiver
{
    public class PenaltyWaiverRequestDetailDto
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public long InsurancePolicyId { get; set; }
        public decimal OutstandingPenaltyAmount { get; set; }
        public decimal RequestedWaiverAmount { get; set; }
        public decimal ApprovedWaiverAmount { get; set; }
    }
}
