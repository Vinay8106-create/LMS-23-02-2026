using Galaxy.Domain.Models;
using System.Collections.ObjectModel;

namespace Finance.Domain
{
    public class PenaltyWaiverRequest : BaseEntity
    {
        public long Id { get; set; }
        public string PenaltyWaiverRequestRefNo { get; set; }
        public long CustomerId { get; set; }
        public string RequestedBy { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public long BranchId { get; set; }
        public virtual User? RequestedByUser { get; set; }
        public virtual User? ApprovedByUser { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public virtual Collection<PenaltyWaiverRequestAssignedOfficer>? PenaltyWaiverRequestAssignedOfficeries { get; set; }
        public virtual Collection<PenaltyWaiverRequestDetail>? PenaltyWaiverRequestDetails { get; set; }
        public virtual Collection<PenaltyWaiverRequestDocument>? PenaltyWaiverRequestDocuments { get; set; }
        public virtual Collection<PenaltyWaiverRequestEmailHistory>? PenaltyWaiverRequestEmailHistories { get; set; }
        public virtual Collection<PenaltyWaiverRequestNotes>? PenaltyWaiverRequestNotes { get; set; }
        public virtual Collection<PenaltyWaiverRequestStatusHistory>? PenaltyWaiverRequestStatusHistories { get; set; }
    }
}
