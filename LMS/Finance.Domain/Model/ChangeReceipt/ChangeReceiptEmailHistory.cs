using Galaxy.Domain.Models;

namespace Finance.Domain
{
    public class ChangeReceiptEmailHistory : BaseEntity
    {
        public long Id { get; set; }
        public long? ChangeReceiptId { get; set; }
        public Guid? CommunicationTrackingId { get; set; }
        public string? SentBy { get; set; }
        public DateTime? SentDate { get; set; }

        /// <summary>
        /// Child Properties
        /// </summary>
        public virtual CommunicationTracking? CommunicationTracking { get; set; }

        /// <summary>
        /// Navigation property to ChangeReceipt
        /// </summary>
        public virtual ChangeReceipt? ChangeReceipt { get; set; }
    }
}
