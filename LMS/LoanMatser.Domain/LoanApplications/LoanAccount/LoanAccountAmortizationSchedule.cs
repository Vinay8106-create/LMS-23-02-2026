namespace LoanMasterModule.Domain
{
    public class LoanAccountAmortizationSchedule
    {
        public long Id { get; set; }
        public long LoanAccountAmortizationId { get; set; }
        public int MonthNo { get; set; }
        public decimal EMI { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public DateTime EMIDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? BalanceAmount { get; set; }
        public int? ScheduleSeqNo { get; set; }
        public decimal? EMIPaid { get; set; }
        public decimal? InterestPaid { get; set; }

        // Navigation Property (optional, recommended for EF Core)
        public virtual LoanAccountAmortization? LoanAccountAmortization { get; set; }
    }
}
