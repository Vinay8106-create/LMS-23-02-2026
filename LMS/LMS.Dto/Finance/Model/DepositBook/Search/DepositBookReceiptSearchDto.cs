using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookReceiptSearchDto : BaseSearch
    {

        [FilterMapping("Receipt.ReceiptCurrencyValue", Operation = FilterOperation.Contains)]
        public string? ReceiptCurrency { get; set; }

        [FilterMapping("Receipt.ReceiptDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? ReceiptDateFrom { get; set; }

        [FilterMapping("Receipt.ReceiptDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? ReceiptDateTo { get; set; }

        [FilterMapping("Receipt.ReceiptStatusValue", Operation = FilterOperation.Equal)]
        public string? ReceiptStatusValue { get; set; }

        [FilterMapping("Receipt.ReceiptNo", Operation = FilterOperation.Contains)]
        public string? ReceiptRefNo { get; set; }

        [FilterMapping("Receipt.CashCounterDepositBookId", Operation = FilterOperation.Equal)]
        public long DepositBookId { get; set; }
    }

    public class DepositBookReceiptSearchResultDto
    {
        [SortableField("Receipt.ReceiptId", IsDefaultSort = true)]
        public long? ReceiptId { get; set; }

        [SortableField("Receipt.ReceiptNo")]
        public string? ReceiptNo { get; set; }

        [SortableField("Receipt.ReceiptDate")]
        public DateTime? ReceiptDate { get; set; }

        [SortableField("Receipt.TotalReceiptAmount")]
        public decimal? TotalReceiptAmount { get; set; }

        [SortableField("Receipt.ReceiptStatus")]
        public string? ReceiptStatus { get; set; }

        [SortableField("Receipt.ReceiptCurrency")]
        public string? ReceiptCurrency { get; set; }
    }
}
