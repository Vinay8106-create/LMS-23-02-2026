namespace LoanMasterModule.Domain
{
    public class LoanAccountAmortization
    {
        public long Id { get; set; }
        public long LoanAccountId { get; set; }
        public long LoanApplicationId { get; set; }
        public decimal TotalPrincipalAmount { get; set; }
        public decimal TotalInterestAmount { get; set; }
        public int TotalMonths { get; set; }
        public decimal EasyMonthlyInstallment { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; } = string.Empty;

        // Navigation Properties (Optional but recommended for EF Core)
        public virtual LoanAccount? LoanAccount { get; set; }
        public virtual LoanApplication? LoanApplication { get; set; }
    }
}
