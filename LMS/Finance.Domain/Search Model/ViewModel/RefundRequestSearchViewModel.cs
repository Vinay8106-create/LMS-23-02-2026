

using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class RefundRequestSearchViewModel
    {
        public long RefundRequestId {  get; set; }
        public string RefundRequestRefNo {  get; set; }
        public DateTime? RequestedDate {  get; set; }
        public string MemberName {  get; set; }
        public string RequestedBy { get; set; }
        public decimal TotalRefundAmount { get; set; }
        public string RefundRequestStatusValue { get; set; }
        public string RefundRequestStatus {  get; set; }
        public string RefundCurrencyValue { get; set; }
        public string RefundCurrency {  get; set; }
        public string MemberNo { get; set; }
    }
}
