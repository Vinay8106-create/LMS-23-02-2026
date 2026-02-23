using Galaxy.Dto;

namespace LMS.Dto
{
    public class LoanApplicationSearch : BaseSearch
    {
        [FilterMapping("LoanApplicationViewModel.LoanApplicationNo", Operation = FilterOperation.Equal)]
        public string? LoanApplicationNo { get; set; }

        [FilterMapping("LoanApplicationViewModel.LoanApplicationCategoryValue", Operation = FilterOperation.Contains)]
        public string? ApplicationCategory { get; set; }

        [FilterMapping("LoanApplicationViewModel.ApplicationTypeValue", Operation = FilterOperation.Contains)]
        public string? ApplicationType { get; set; }

        [FilterMapping("LoanApplicationViewModel.ApplicationSubTypeValue", Operation = FilterOperation.Contains)]
        public string? ApplicationSubType { get; set; }

        [FilterMapping("LoanApplicationViewModel.LoanTypeValue", Operation = FilterOperation.Contains)]
        public string? LoanType { get; set; }

        [FilterMapping("LoanApplicationViewModel.PrimaryApplicantName", Operation = FilterOperation.Contains)]
        public string? ApplicantName { get; set; }

        [FilterMapping("LoanApplicationViewModel.ApplicationStatusValue", Operation = FilterOperation.Contains)]
        public string? Statusvalue { get; set; }

        [FilterMapping("LoanApplicationViewModel.ReceivedDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? ReceivedDateFrom { get; set; }

        [FilterMapping("LoanApplicationViewModel.ReceivedDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? ReceivedDateTo { get; set; }

    }
    public class LoanApplicationSearchResults
    {
        [SortableField("LoanApplicationViewModel.LoanApplicationId", IsDefaultSort = true)]
        public long LoanApplicationId { get; set; }

        [SortableField("LoanApplicationViewModel.LoanApplicationNo")]
        public string? LoanApplicationNo { get; set; }

        [SortableField("LoanApplicationViewModel.PrimaryApplicantName")]
        public string? PrimaryApplicantName { get; set; }

        [SortableField("LoanApplicationViewModel.StudentName")]
        public string? StudentName { get; set; }
        [SortableField("LoanApplicationViewModel.LoanApplicationCategoryValue")]
        public string? LoanApplicationCategoryValue { get; set; }

        [SortableField("LoanApplicationViewModel.Category")]
        public string? Category { get; set; }

        [SortableField("LoanApplicationViewModel.ApplicationTypeValue")]
        public string? ApplicationTypeValue { get; set; }

        [SortableField("LoanApplicationViewModel.ApplicationType")]
        public string? ApplicationType { get; set; }

        [SortableField("LoanApplicationViewModel.ApplicationSubTypeValue")]
        public string? ApplicationSubTypeValue { get; set; }

        [SortableField("LoanApplicationViewModel.ApplicationSubType")]
        public string? ApplicationSubType { get; set; }

        [SortableField("LoanApplicationViewModel.LoanTypeValue")]
        public string? LoanTypeValue { get; set; }

        [SortableField("LoanApplicationViewModel.LoanType")]
        public string? LoanType { get; set; }

        [SortableField("LoanApplicationViewModel.ReceivedDate")]
        public DateTime? ReceivedDate { get; set; }

        [SortableField("LoanApplicationViewModel.TotalLoanAmount")]
        public decimal? TotalLoanAmount { get; set; }

        [SortableField("LoanApplicationViewModel.ApplicationStatusValue")]
        public string? ApplicationStatusValue { get; set; }

        [SortableField("LoanApplicationViewModel.Status")]
        public string? Status { get; set; }
    }
}
