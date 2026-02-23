using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanMasterDraftSearch : BaseSearch
    {
        [FilterMapping("ViewModel.LoanTypeValue", Operation = FilterOperation.Contains)]
        public string? LoanTypeValue { get; set; }

        [FilterMapping("ViewModel.LoanApplicationTypeValue", Operation = FilterOperation.Contains)]
        public string? LoanApplicationTypeValue { get; set; }

        [FilterMapping("ViewModel.LoanCode", Operation = FilterOperation.Contains)]
        public string? LoanCode { get; set; }

        [FilterMapping("ViewModel.EffectiveDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? EffectiveDateFrom { get; set; }

        [FilterMapping("ViewModel.EffectiveDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? EffectiveDateTo { get; set; }

    }

    public class LoanMasterDraftSearchResults
    {
        [SortableField("ViewModel.Id", IsDefaultSort = true)]
        public long Id { get; set; }

        [SortableField("ViewModel.LoanTypeValue")]
        public string? LoanTypeValue { get; set; }

        [SortableField("ViewModel.LoanType")]
        public string? LoanType { get; set; }

        [SortableField("ViewModel.LoanApplicationTypeValue")]
        public string? LoanApplicationTypeValue { get; set; }

        [SortableField("ViewModel.LoanApplicationType")]
        public string? LoanApplicationType { get; set; }

        [SortableField("ViewModel.LoanCode")]
        public string? LoanCode { get; set; }

        [SortableField("ViewModel.EffectiveDate")]
        public DateTime? EffectiveDate { get; set; }

        [SortableField("ViewModel.DraftStatusValue")]
        public string? DraftStatusValue { get; set; }

        [SortableField("ViewModel.DraftStatus")]
        public string? DraftStatus { get; set; }

        [SortableField("ViewModel.StatusValue")]
        public string? StatusValue { get; set; }

        [SortableField("ViewModel.Status")]
        public string? Status { get; set; }
    }
}


