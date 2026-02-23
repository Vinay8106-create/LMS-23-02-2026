

namespace Finance.Domain
{
    public class CashierSearchViewModel
    {
        public long Id { get; set; }
        public long CashierId { get; set; }
        public string? BranchValue { get; set; }
        public string? BranchDescription { get; set; }
        public string? CashCounterRefNo { get; set; }
        public string? CashCounterNo { get; set; }
        public string? CashCounterCode { get; set; }
        public string? CashCounterName { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? LastDateOfOperation { get; set; }
        public string? StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string? AssignedCashier { get; set; }
        public string? AssignedTo { get; set; }
    }
}
