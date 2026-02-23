namespace LoanMasterModule.Domain
{
    public class LoanApplicationSearchViewModel
    {
        public long LoanApplicationId { get; set; }
        public string? LoanApplicationNo { get; set; }
        public string? PrimaryApplicantName { get; set; }
        public string? StudentName { get; set; }
        public string? LoanApplicationCategoryValue { get; set; }
        public string? Category { get; set; }
        public string? ApplicationTypeValue { get; set; }
        public string? ApplicationType { get; set; }     
        public DateTime? ReceivedDate { get; set; }
        public string? ApplicationSubTypeValue { get; set; }
        public string? ApplicationSubType { get; set; }
        public string? LoanTypeValue { get; set; }
        public string? LoanType { get; set; }
        public decimal? TotalLoanAmount { get; set; }
        public string? ApplicationStatusValue { get; set; }
        public string? Status { get; set; }
    }
}

