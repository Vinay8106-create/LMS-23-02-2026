namespace LMS.Dto
{
    public class PenaltyWaiverRequestAssignedOfficerDto
    {
        public long Id { get; set; }
        public long PenaltyWaiverRequestId { get; set; }
        public string AssignedTo { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string? AssignedBy { get; set; }
        public string StatusValue { get; set; }
        public string StatusDescription { get; set; }
    }
}
