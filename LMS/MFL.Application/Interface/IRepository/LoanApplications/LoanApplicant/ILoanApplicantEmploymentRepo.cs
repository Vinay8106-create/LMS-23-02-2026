using Galaxy.Application;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicantEmploymentRepo : IRepository<LoanApplicantEmployment>
    {
        Task<LoanApplicantEmployment> GetLoanApplicantEmploymentById(long loanApplicantEmploymentId, bool isTracking = false);
        Task<LoanApplicantEmploymentSectionDto> GetAllLoanApplicantsById(long loanApplicantId);
    }
}