namespace LoanMasterModule.Domain
{
    public class LoanMasterDraftSearchViewModel
    {
        public long Id { get; set; }
        public string? LoanTypeValue { get; set; }
        public string? LoanType { get; set; }
        public string? LoanApplicationTypeValue { get; set; }
        public string? LoanApplicationType { get; set; }
        public string? LoanCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? DraftStatusValue { get; set; }
        public string? DraftStatus { get; set; }
        public string? StatusValue { get; set; }
        public string? Status { get; set; }

    }
}
