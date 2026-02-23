using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain
{

    public class LoanApplicantEmployment : BaseEntity
    {

        public long Id { get; set; }

        public long LoanApplicantId { get; set; }

        public string EmployerRefNo { get; set; }

        public string EmployerName { get; set; }

        public int OccupationId { get; set; }

        public string OccupationValue { get; set; }

        public virtual ConfigValue? Occupation { get; set; }

        public int DesignationId { get; set; }

        public string DesignationValue { get; set; }

        public virtual ConfigValue? Designation { get; set; }

        public string EmployeeNo { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public char? SpouseWorking { get; set; }

        public decimal MonthlySalaryIncome { get; set; }

        public decimal MonthlyOtherIncome { get; set; }

        public virtual LoanApplicant? LoanApplicant { get; set; }

    }

}

