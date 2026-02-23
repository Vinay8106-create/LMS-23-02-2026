using Galaxy.Application;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LoanMasterModule.Domain;

using System.Threading.Tasks;

namespace LoanMasterModule.Application

{

    public interface ILoanApplicantEducationRepo : IRepository<LoanApplicantEducation>

    {

        Task<LoanApplicantEducation> GetLoanApplicantEducationById(long loanApplicantEducationId, bool isTracking = false);

        Task<LoanApplicantEducationSectionDto> GetAllLoanApplicantsById(long loanApplicantId);

    }

}

