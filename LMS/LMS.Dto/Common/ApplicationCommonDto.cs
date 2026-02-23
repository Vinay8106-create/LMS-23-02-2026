using Galaxy.Dto;

namespace LMS.Dto
{
    public class ApplicationNotesDetail
    {
        public long Id { get; set; }
        public long? LoanApplicationId { get; set; }
        public string Notes { get; set; }
        public string EnteredBy { get; set; }
        public string EnteredByFullName { get; set; }
        public DateTime EnteredDate { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public DDL? NotesDDL { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class ApplicationNotesDetailSectionDto
    {
        public List<ApplicationNotesDetail>? Items { get; set; }
    }

    public class ApplicationAssignedOfficer
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string? AssignedToTheOfficer { get; set; }
        public string? AssignedToFullName { get; set; }
        public string? AssignedByTheOfficer { get; set; }
        public string? AssignedByFullName { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        public string? Status { get; set; }
        public DateTime AssignedDate { get; set; }
        public int? BranchId { get; set; }
        public string? BranchValue { get; set; }
        public string? Branch { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
        public int Version { get; set; }
        public List<DDLClass>? UserDDLs { get; set; }

    }

    public class ApplicationAssignedOfficerSectionDto
    {
        public List<ApplicationAssignedOfficer>? Items { get; set; }
    }
}
