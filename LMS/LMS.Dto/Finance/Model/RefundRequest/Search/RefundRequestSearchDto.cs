using Galaxy.Dto;

namespace LMS.Dto
{
    public class RefundRequestSearchDto : BaseSearch
    {
        [FilterMapping("RefundRequestSearchViewModel.RefundRequestRefNo", Operation = FilterOperation.Contains)]
        public string? RefundRequestRefNo { get; set; }

        [FilterMapping("RefundRequestSearchViewModel.RequestedDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? RequestedDateFrom { get; set; }

        [FilterMapping("RefundRequestSearchViewModel.RequestedDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? RequestedDateTo { get; set; }

        [FilterMapping("RefundRequestSearchViewModel.RefundRequestStatusValue", Operation = FilterOperation.Equal)]
        public string? RefundRequestStatusValue { get; set; }

        [FilterMapping("RefundRequestSearchViewModel.RefundCurrencyValue", Operation = FilterOperation.Equal)]
        public string? RefundCurrencyValue { get; set; }

        [FilterMapping("RefundRequestSearchViewModel.CustomerRefNo", Operation = FilterOperation.Contains)]
        public string? CustomerRefNo { get; set; }
    }

    public class RefundRequestSearchResultDto
    {
        [SortableField("RefundRequestSearchViewModel.RefundRequestId", IsDefaultSort = true)]
        public long RefundRequestId { get; set; }

        [SortableField("RefundRequestSearchViewModel.RefundRequestRefNo")]
        public string RefundRequestRefNo { get; set; }

        [SortableField("RefundRequestSearchViewModel.CustomerRefNo")]
        public string CustomerRefNo { get; set; }

        [SortableField("RefundRequestSearchViewModel.CustomerName")]
        public string CustomerName { get; set; }

        [SortableField("RefundRequestSearchViewModel.RequestedDate")]
        public DateTime? RequestedDate { get; set; }

        [SortableField("RefundRequestSearchViewModel.RefundRequestStatus")]
        public string RefundRequestStatus { get; set; }

        [SortableField("RefundRequestSearchViewModel.RefundRequestStatusValue")]
        public string RefundRequestStatusValue { get; set; }

        [SortableField("RefundRequestSearchViewModel.RefundCurrency")]
        public string RefundCurrency { get; set; }

        [SortableField("RefundRequestSearchViewModel.RefundCurrencyValue")]
        public string RefundCurrencyValue { get; set; }

        [SortableField("RefundRequestSearchViewModel.TotalRefundAmount")]
        public decimal? TotalRefundAmount { get; set; }

        [SortableField("RefundRequestSearchViewModel.RequestedBy")]
        public string RequestedBy { get; set; }
    }
}
