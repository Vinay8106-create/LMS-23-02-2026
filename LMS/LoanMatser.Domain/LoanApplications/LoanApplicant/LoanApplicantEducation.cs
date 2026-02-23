using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicantEducation : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicantId { get; set; }
        public string CourseName { get; set; }
        public string? DegreeName { get; set; }
        public string UniversitySchoolName { get; set; }
        public int CompletionYear { get; set; }
        public string? Grade { get; set; }

        public virtual LoanApplicant? LoanApplicant { get; set; }

    }
}