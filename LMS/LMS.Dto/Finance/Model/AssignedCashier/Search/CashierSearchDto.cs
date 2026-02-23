using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashierSearchDto : BaseSearch
    {
        [FilterMapping("cashierSearchViewModel.CashCounterName", Operation = FilterOperation.Contains)]
        public string CounterName { get; set; }

        [FilterMapping("cashierSearchViewModel.CashCounterNo", Operation = FilterOperation.Contains)]
        public string CounterNo { get; set; }

        [FilterMapping("cashierSearchViewModel.StatusValue", Operation = FilterOperation.Contains)]
        public string CounterStatusValue { get; set; }

        [FilterMapping("cashierSearchViewModel.EffectiveDate.Date", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("cashierSearchViewModel.EffectiveDate.Date", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? EffectiveDateTo { get; set; }

        [FilterMapping("cashierSearchViewModel.CashCounterCode", Operation = FilterOperation.Contains)]
        public string CounterCode { get; set; }

        [FilterMapping("cashierSearchViewModel.BranchValue", Operation = FilterOperation.Contains)]
        public string BranchValue { get; set; }

        [FilterMapping("cashierSearchViewModel.AssignedTo", Operation = FilterOperation.Contains)]
        public string AssignedCashier { get; set; }
    }

    public class CashierSearchResultsDto
    {
        [SortableField("cashierSearchViewModel.Id")]
        public long Id { get; set; }
        [SortableField("cashierSearchViewModel.CashierId")]
        public long CashierId { get; set; }

        [SortableField("cashierSearchViewModel.BranchValue")]
        public string Branch { get; set; }

        [SortableField("cashierSearchViewModel.CashCounterRefNo")]
        public string CounterRefNo { get; set; }

        [SortableField("cashierSearchViewModel.CashCounterNo")]
        public string CounterNo { get; set; }

        [SortableField("cashierSearchViewModel.CashCounterCode")]
        public string CounterCode { get; set; }

        [SortableField("cashierSearchViewModel.CashCounterName")]
        public string CounterName { get; set; }

        [SortableField("cashierSearchViewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("cashierSearchViewModel.EffectiveDate")]
        public DateTime? LastDateOfOperation { get; set; }

        [SortableField("cashierSearchViewModel.StatusValue")]
        public string Status { get; set; }

        [SortableField("cashierSearchViewModel.AssignedCashier")]
        public string AssignedCashier { get; set; }
    }
}
