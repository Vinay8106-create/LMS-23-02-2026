using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class RefundRequest : BaseEntity
    {
        public long Id { get; set; }
        public long? CustomerId { get; set; }
        public long? OrganizationId { get; set; }
        public long? FromBankId { get; set; }
        public string RefundRequestRefNo { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestedBy { get; set; }
        public decimal TotalRefundAmount { get; set; }
        public int RefundRequestStatusId { get; set; }
        public string RefundRequestStatusValue { get; set; }
        public int RefundRequestTypeId { get; set; }
        public string RefundRequestTypeValue { get; set; }
        public bool? IsCustomer { get; set; }
        public int RefundCurrencyId { get; set; }
        public string RefundCurrencyValue { get; set; }
        public virtual User? RequestedUser { get; set; }
        public virtual ConfigValue? refundRequestStatus { get; set; }
        public virtual ConfigValue? refundCurrency { get; set; }
        public virtual Collection<RefundRequestDetail>? refundRequestDetails { get; set; }
        public virtual RefundRequestPayment? refundRequestPayment { get; set; }
        public virtual Collection<RefundRequestNotes>? refundRequestNotes { get; set; }
        public virtual Collection<RefundRequestStatusHistory>? refundRequestStatusHistories { get; set; }
        public virtual Collection<RefundRequestEmailHistory>? refundRequestEmailHistories { get; set; }
        public virtual Collection<RefundRequestAssignedOfficerHistory>? refundRequestAssignedOfficerHistories { get; set; }

    }

}
