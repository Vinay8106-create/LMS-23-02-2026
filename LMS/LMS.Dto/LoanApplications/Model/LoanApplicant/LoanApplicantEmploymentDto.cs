using Galaxy.Dto;

namespace LMS.Dto.LoanApplications.Model.LoanApplicant

{

    public class LoanApplicantEmploymentDto

    {

        public long Id { get; set; }

        public long LoanApplicantId { get; set; }

        public string EmployerRefNo { get; set; }

        public string EmployerName { get; set; }

        public int OccupationId { get; set; }

        public string OccupationValue { get; set; }

        public string? OccupationDescription { get; set; }

        public int DesignationId { get; set; }

        public string DesignationValue { get; set; }

        public string? DesignationDescription { get; set; }

        public string EmployeeNo { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public char? SpouseWorking { get; set; }

        public decimal MonthlySalaryIncome { get; set; }

        public decimal MonthlyOtherIncome { get; set; }

        public int Version { get; set; }

        public AppMessage? Message { get; set; } = new AppMessage();

    }

    public class LoanApplicantEmploymentSectionDto

    {

        public List<LoanApplicantEmploymentDto>? Items { get; set; }

    }

}

