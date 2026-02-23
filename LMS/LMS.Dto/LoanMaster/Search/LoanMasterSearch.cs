using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanMasterSearch : BaseSearch
    {
        [FilterMapping("LoanMasterViewModel.LoanTypeValue", Operation = FilterOperation.Contains)]
        public string? LoanType { get; set; }

        [FilterMapping("LoanMasterViewModel.LoanCode", Operation = FilterOperation.Contains)]
        public string? LoanCode { get; set; }

        [FilterMapping("LoanMasterViewModel.EffectiveDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("LoanMasterViewModel.EffectiveDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? EffectiveDateTo { get; set; }

    }

    public class LoanMasterSearchResults
    {
        [SortableField("LoanMasterViewModel.Id", IsDefaultSort = true)]
        public long Id { get; set; }

        [SortableField("LoanMasterViewModel.LoanTypeValue")]
        public string? LoanTypeValue { get; set; }

        [SortableField("LoanMasterViewModel.LoanType")]
        public string? LoanType { get; set; }

        [SortableField("LoanMasterViewModel.LoanCode")]
        public string? LoanCode { get; set; }

        [SortableField("VieLoanMasterViewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("LoanMasterViewModel.StatusValue")]
        public string? StatusValue { get; set; }

        [SortableField("LoanMasterViewModel.Status")]
        public string? Status { get; set; }
    }
}
