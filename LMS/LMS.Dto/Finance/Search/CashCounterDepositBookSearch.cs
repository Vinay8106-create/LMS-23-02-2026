using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterDepositBookSearch : BaseSearch
    {
        [FilterMapping("ViewModel.DepositBookNo", Operation = FilterOperation.Contains)]
        public string? DepositBookNo { get; set; }

        [FilterMapping("ViewModel.StatusValue", Operation = FilterOperation.Contains)]
        public string? StatusValue { get; set; }

        [FilterMapping("ViewModel.ReceiptStatusValue", Operation = FilterOperation.Equal)]
        public string? ReceiptStatusValue { get; set; }

        [FilterMapping("ViewModel.EffectiveDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("ViewModel.EffectiveDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? EffectiveDateTo { get; set; }

        [FilterMapping("ViewModel.CashCounterId", Operation = FilterOperation.Equal)]
        public long CashCounterId { get; set; }
    }

    public class CashCounterDepositBookSearchResults
    {

        [SortableField("ViewModel.Id", IsDefaultSort = true)]
        public long? Id { get; set; }

        [SortableField("ViewModel.CashCounterId")]
        public long? CashCounterId { get; set; }

        [SortableField("ViewModel.DepositBookNo")]
        public string? DepositBookNo { get; set; }

        [SortableField("ViewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("ViewModel.StatusValue")]
        public string? StatusValue { get; set; }

        [SortableField("ViewModel.StatusDescription")]
        public string? StatusDescription { get; set; }

        [SortableField("ViewModel.CashierName")]
        public string? CashierName { get; set; }

        [SortableField("ViewModel.TotalReceiptAmount")]
        public decimal? TotalReceiptAmount { get; set; }

        [SortableField("ViewModel.TotalReceiptCount")]
        public int? TotalReceiptCount { get; set; }
    }
}
