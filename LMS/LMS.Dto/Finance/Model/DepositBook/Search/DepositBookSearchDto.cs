using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookSearchDto : BaseSearch
    {
        [FilterMapping("DepositBookSearchViewModel.DepositBookNo", Operation = FilterOperation.Contains)]
        public string DepositBookNo { get; set; }

        [FilterMapping("DepositBookSearchViewModel.BranchValue", Operation = FilterOperation.Equal)]
        public string Branch { get; set; }

        [FilterMapping("DepositBookSearchViewModel.CashCounterNo", Operation = FilterOperation.Contains)]
        public string CashCounterNo { get; set; }

        [FilterMapping("DepositBookSearchViewModel.EffectiveDate", IsCustomHandling = true)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("DepositBookSearchViewModel.EffectiveDate", IsCustomHandling = true)]
        public DateTime? EffectiveDateTo { get; set; }

        [FilterMapping("DepositBookSearchViewModel.AssignedTo", Operation = FilterOperation.Equal)]
        public string? AssignedTo { get; set; }

        [FilterMapping("DepositBookSearchViewModel.StatusValue", Operation = FilterOperation.Equal)]
        public string? StatusValue { get; set; }
    }
    public class DepositBookSearchResultDto
    {
        [SortableField("DepositBookSearchViewModel.Id", IsDefaultSort = true)]
        public long Id { get; set; }

        [SortableField("DepositBookSearchViewModel.DepositBookNo")]
        public string DepositBookNo { get; set; }

        [SortableField("DepositBookSearchViewModel.BranchValue")]
        public string Branch { get; set; }

        [SortableField("DepositBookSearchViewModel.CashCounterNo")]
        public string CashCounterNo { get; set; }

        [SortableField("DepositBookSearchViewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("DepositBookSearchViewModel.Status")]
        public string Status { get; set; }

        [SortableField("DepositBookSearchViewModel.StatusValue")]
        public string StatusValue { get; set; }

        [SortableField("DepositBookSearchViewModel.totalReceiptAmount")]
        public decimal? TotalReceiptAmount { get; set; }

        [SortableField("DepositBookSearchViewModel.AssignedTo")]
        public string cashier { get; set; }
    }
}
