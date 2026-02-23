using Galaxy.Dto;

namespace LMS.Dto
{
    public class ReceiptSearchDto : BaseSearch
    {
        [FilterMapping("Receipt.ReceiptNo", Operation = FilterOperation.Contains)]
        public string? ReceiptRefNo { get; set; }

        [FilterMapping("Receipt.DepositBookNo", Operation = FilterOperation.Contains)]
        public string? DepositBookNo { get; set; }

        [FilterMapping("Receipt.EmployerRefNo", Operation = FilterOperation.Contains)]
        public string? EmployerRefNo { get; set; }

        [FilterMapping("Receipt.MemberNo", Operation = FilterOperation.Contains)]
        public string? MemberNo { get; set; }

        [FilterMapping("Receipt.ReceiptCurrencyValue", Operation = FilterOperation.Contains)]
        public string? ReceiptCurrency { get; set; }

        [FilterMapping("Receipt.ReceiptDate", IsCustomHandling = true)]
        public DateTime? ReceiptDateFrom { get; set; }

        [FilterMapping("Receipt.ReceiptDate", IsCustomHandling = true)]
        public DateTime? ReceiptDateTo { get; set; }

        [FilterMapping("Receipt.ReceiptStatusValue", Operation = FilterOperation.Equal)]
        public string? ReceiptStatusValue { get; set; }

    }
    public class ReceiptSearchResultsDto
    {
        [SortableField("Receipt.ReceiptId")]
        public long? ReceiptId { get; set; }

        [SortableField("Receipt.ReceiptNo")]
        public string? ReceiptNo { get; set; }

        [SortableField("Receipt.ReceiptFor")]
        public string? ReceiptFor { get; set; }

        [SortableField("Receipt.DepositBookNo")]
        public string? DepositBookNo { get; set; }

        [SortableField("Receipt.ReceiptDate")]
        public DateTime? ReceiptDate { get; set; }

        [SortableField("Receipt.TotalReceiptAmount")]
        public decimal? TotalReceiptAmount { get; set; }

        [SortableField("Receipt.ReceiptStatus")]
        public string? ReceiptStatus { get; set; }
    }
}
