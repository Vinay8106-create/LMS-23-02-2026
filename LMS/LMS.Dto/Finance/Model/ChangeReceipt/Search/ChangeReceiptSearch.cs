using Galaxy.Dto;

namespace InsureMet.Dto
{
    public class ChangeReceiptSearch : BaseSearch
    {
        [FilterMapping("ChangeReceipt.ChangeReceiptRefNo", Operation = FilterOperation.Contains)]
        public string? ReceiptRefNo { get; set; }

        [FilterMapping("ChangeReceipt.DepositBookNo", Operation = FilterOperation.Contains)]
        public string? DepositBookNo { get; set; }

        [FilterMapping("ChangeReceipt.MemberNo", Operation = FilterOperation.Contains)]
        public string? MemberNo { get; set; }

        [FilterMapping("ChangeReceipt.ReceiptCurrenyValue", Operation = FilterOperation.Contains)]
        public string? ReceiptCurrency { get; set; }

        [FilterMapping("ChangeReceipt.ReceiptDate", Operation = FilterOperation.GreaterThanOrEqual)]
        public DateTime? ReceiptDateFrom { get; set; }

        [FilterMapping("ChangeReceipt.ReceiptDate", Operation = FilterOperation.LessThanOrEqual)]
        public DateTime? ReceiptDateTo { get; set; }

        [FilterMapping("ChangeReceipt.ChangeReceiptStatusValue", Operation = FilterOperation.Equal)]
        public string? ReceiptStatusValue { get; set; }

    }
    public class ChangeReceiptSearchResults
    {
        [SortableField("ChangeReceipt.ChangeReceiptId")]
        public long? ChangeReceiptId { get; set; }

        [SortableField("ChangeReceipt.ChangeReceiptRefNo")]
        public string? ChangeReceiptRefNo { get; set; }

        [SortableField("ChangeReceipt.ReceiptFor")]
        public string? ReceiptFor { get; set; }

        [SortableField("ChangeReceipt.DepositBookNo")]
        public string? DepositBookNo { get; set; }

        [SortableField("ChangeReceipt.ReceiptDate")]
        public DateTime? ReceiptDate { get; set; }

        [SortableField("ChangeReceipt.TotalReceiptAmount")]
        public decimal? TotalReceiptAmount { get; set; }

        [SortableField("ChangeReceipt.ChangeReceiptStatus")]
        public string? ChangeReceiptStatus { get; set; }

        [SortableField("ChangeReceipt.OfficerName")]
        public string? AssignedOfficerName { get; set; }

        [SortableField("ChangeReceipt.ChangeReceiptStatusValue")]
        public string? ReceiptStatusValue { get; set; }
    }
}
