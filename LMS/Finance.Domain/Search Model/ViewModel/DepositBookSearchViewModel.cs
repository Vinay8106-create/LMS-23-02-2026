
namespace Finance.Domain
{
    public class DepositBookSearchViewModel
    {
        public long Id { get; set; }
        public string DepositBookNo { get; set; }
        public string Branch { get; set; }
        public string BranchValue { get; set; }
        public string CashCounterNo { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Status { get; set; }
        public string StatusValue { get; set; }
        public string AssignedTo { get; set; }
        public string Cashier { get; set; }
        public decimal TotalReceiptAmount { get; set; }
    }
}
