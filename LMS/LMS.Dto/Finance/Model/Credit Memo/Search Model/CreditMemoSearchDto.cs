using Galaxy.Dto;

namespace LMS.Dto
{
    public class CreditMemoSearchDto : BaseSearch
    {
        [FilterMapping("CreditMemoViewModel.CreditMemoRefNo", Operation = FilterOperation.Contains)]
        public string? CreditMemoRefNo { get; set; }

        [FilterMapping("CreditMemoViewModel.CustomerName", Operation = FilterOperation.Contains)]
        public string? CustomerName { get; set; }

        [FilterMapping("CreditMemoViewModel.CreditMemoDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateOnly? CreditMemoDateFrom { get; set; }

        [FilterMapping("CreditMemoViewModel.CreditMemoDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateOnly? CreditMemoDateTo { get; set; }

        [FilterMapping("CreditMemoViewModel.RemittanceId", Operation = FilterOperation.Equal)]
        public long? RemittanceId { get; set; }

        [FilterMapping("CreditMemoViewModel.CurrencyValue", Operation = FilterOperation.Contains)]
        public string? CurrencyValue { get; set; }

        [FilterMapping("CreditMemoViewModel.CreditMemoAmount", Operation = FilterOperation.GreaterThanOrEqual)]
        public decimal? CreditMemoAmountFrom { get; set; }

        [FilterMapping("CreditMemoViewModel.CreditMemoAmount", Operation = FilterOperation.LessThanOrEqual)]
        public decimal? CreditMemoAmountTo { get; set; }

        [FilterMapping("CreditMemoViewModel.CreditMemoStatusValue", Operation = FilterOperation.Contains)]
        public string? StatusValue { get; set; }
    }
    public class CreditMemoSearchResultsDto
    {
        [SortableField("CreditMemoViewModel.Id", IsDefaultSort = true)]
        public long? Id { get; set; }

        [SortableField("CreditMemoViewModel.CreditMemoRefNo")]
        public string? CreditMemoRefNo { get; set; }

        [SortableField("CreditMemoViewModel.CustomerName")]
        public string? CustomerName { get; set; }

        [SortableField("CreditMemoViewModel.CreditMemoDate")]
        public DateOnly? CreditMemoDate { get; set; }

        [SortableField("CreditMemoViewModel.CurrencyValue")]
        public string? CurrencyValue { get; set; }

        [SortableField("CreditMemoViewModel.CurrencyDescription")]
        public string? CurrencyDescription { get; set; }

        [SortableField("CreditMemoViewModel.CreditMemoAmount")]
        public decimal? CreditMemoAmount { get; set; }

        [SortableField("CreditMemoViewModel.AvailableAmount")]
        public decimal? AvailableAmount { get; set; }

        [SortableField("CreditMemoViewModel.RemittanceId")]
        public long? RemittanceId { get; set; }

        [SortableField("CreditMemoViewModel.CreditMemoStatusValue")]
        public string? StatusValue { get; set; }

        [SortableField("CreditMemoViewModel.CreditMemoStatusDescription")]
        public string? StatusDescription { get; set; }
    }
}
