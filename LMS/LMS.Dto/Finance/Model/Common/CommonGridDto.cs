using Galaxy.Dto;

namespace LMS.Dto
{
    public class NotesSection
    {
        public List<NoteDetails> Items { get; set; } = new List<NoteDetails>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class NoteDetails
    {
        public long Id { get; set; }
        public long ForeignKey { get; set; }
        public string Content { get; set; }
        public string? EnteredBy { get; set; }
        public string? EnteredByUserLoginId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public bool IsReloadAssignOfficer { get; set; }
        public bool IsReloadEmail { get; set; }
        public bool IsReloadStatus { get; set; }
        public bool IsReloadParent { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }

    public class AssignedOfficerSection
    {
        public bool showSelfAssignButton { get; set; } = false;
        public bool showReAssignButton { get; set; } = false;
        public List<AssignedOfficerDetails> Items { get; set; } = new List<AssignedOfficerDetails>();
        public AppMessage Msg { get; set; } = new AppMessage();

    }
    public class AssignedOfficerDetails
    {
        public long Id { get; set; }
        public long ApplicationId { get; set; }
        public long ForeignKey { get; set; }
        public string AssignedTo { get; set; }
        public string AssignedBy { get; set; }
        public DateTime? AssignmentDate { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public string BranchValue { get; set; }
        public bool IsValidateScreen { get; set; }
        public bool IsReloadAssignOfficer { get; set; }
        public bool IsReloadEmailTab { get; set; }
        public bool IsReloadParentDiv { get; set; }
        public bool showSelfAssignButton { get; set; } = false;
        public bool showReAssignButton { get; set; } = false;
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }

    public class StatusHistorySection
    {
        public List<StatusHistoryDetails> Items { get; set; } = new List<StatusHistoryDetails>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class StatusHistoryDetails
    {
        public long Id { get; set; }
        public long ForeignKey { get; set; }
        public string ChangedBy { get; set; }
        public DateTime? ChangeDate { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public int Version { get; set; }

    }

    public class EmailHistorySection
    {
        public List<EmailHistoryDetails> Items { get; set; } = new List<EmailHistoryDetails>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class EmailHistoryDetails
    {
        public long Id { get; set; }
        public long ForeignKey { get; set; }
        public Guid CommunicationTrackingId { get; set; }
        public string SentBy { get; set; }
        public string SenderEmail { get; set; }
        public string RecipientEmail { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public DateTime? SentDate { get; set; }
        public int Version { get; set; }

    }

    public class checklistSection
    {
        public List<ChecklistDetail> Items { get; set; } = new List<ChecklistDetail>();
        public AppMessage? Msg { get; set; } = new AppMessage();
    }
    public class ChecklistDetail
    {
        public long? Id { get; set; }
        public long ForginKey { get; set; }
        public long ChecklistConfigurationId { get; set; }
        public string? ChecklistDescription { get; set; }
        public bool IsChecked { get; set; }
        public bool IsSecondChecked { get; set; }
        public string? SecondCheckedBy { get; set; }
        public DateTime? SecondCheckedDateTime { get; set; }
        public string CheckedBy { get; set; }
        public DateTime? CheckedDateTime { get; set; }
        public string? CheckedByUserLoginId { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsSecondLevelCheckRequired { get; set; }

    }


}
