namespace LoanMasterModule.Domain
{
    public class LoanMasterSearchViewModel
    {
        public long Id { get; set; }
        public string? LoanTypeValue { get; set; }
        public string? LoanType { get; set; }
        public string? LoanCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? StatusValue { get; set; }
        public string? Status { get; set; }
    }
}
