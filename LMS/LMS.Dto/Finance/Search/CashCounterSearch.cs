using Galaxy.Dto;

namespace LMS.Dto
{
    public class CashCounterSearch : BaseSearch
    {

        [FilterMapping("viewModel.CashCounterRefNo", Operation = FilterOperation.Contains)]
        public string? CashCounterRefNo { get; set; }

        [FilterMapping("viewModel.CashCounterName", Operation = FilterOperation.Contains)]
        public string? CashCounterName { get; set; }

        [FilterMapping("viewModel.CashCounterNo", Operation = FilterOperation.Contains)]
        public string? CashCounterNo { get; set; }

        [FilterMapping("viewModel.StatusValue", Operation = FilterOperation.Contains)]
        public string? StatusValue { get; set; }

        [FilterMapping("viewModel.CashCounterCode", Operation = FilterOperation.Contains)]
        public string? CashCounterCode { get; set; }

        [FilterMapping("viewModel.BranchValue", Operation = FilterOperation.Contains)]
        public string? BranchValue { get; set; }

        [FilterMapping("viewModel.AssignedCashier", Operation = FilterOperation.Contains)]
        public string? AssignedCashier { get; set; }

        [FilterMapping("viewModel.EffectiveDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("viewModel.EffectiveDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? EffectiveDateTo { get; set; }
    }

    public class CashCounterSearchResults
    {

        [SortableField("viewModel.Id", IsDefaultSort = true)]
        public long Id { get; set; }

        [SortableField("viewModel.BranchValue")]
        public string? BranchValue { get; set; }

        [SortableField("viewModel.BranchDescription")]
        public string? BranchDescription { get; set; }

        [SortableField("viewModel.CashCounterRefNo")]
        public string? CashCounterRefNo { get; set; }

        [SortableField("viewModel.CashCounterNo")]
        public string? CashCounterNo { get; set; }

        [SortableField("viewModel.CashCounterCode")]
        public string? CashCounterCode { get; set; }

        [SortableField("viewModel.CashCounterName")]
        public string? CashCounterName { get; set; }

        [SortableField("viewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("viewModel.LastDateOfOperation")]
        public DateTime? LastDateOfOperation { get; set; }

        [SortableField("viewModel.StatusValue")]
        public string? StatusValue { get; set; }

        [SortableField("viewModel.StatusDescription")]
        public string StatusDescription { get; set; }

    }
}
