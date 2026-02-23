using Galaxy.Dto;

namespace LMS.Dto.LoanApplications.Model.LoanApplicant
{
    public class LoanApplicantEducationDto
    {
        public long Id { get; set; }
        public long LoanApplicantId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string? DegreeName { get; set; }
        public string UniversitySchoolName { get; set; } = string.Empty;
        public int CompletionYear { get; set; }
        public string? Grade { get; set; }
        public int Version { get; set; }
        public AppMessage? Message { get; set; } = new AppMessage();
    }

    public class LoanApplicantEducationSectionDto
    {
        public List<LoanApplicantEducationDto>? Items { get; set; }
    }
}