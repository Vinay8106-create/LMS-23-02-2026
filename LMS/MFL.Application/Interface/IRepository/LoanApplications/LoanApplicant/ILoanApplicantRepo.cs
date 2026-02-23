using Galaxy.Application;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LoanMasterModule.Domain;

using System.Threading.Tasks;

namespace LoanMasterModule.Application

{

    public interface ILoanApplicantRepo : IRepository<LoanApplicant>

    {

        Task<LoanApplicant> GetLoanApplicantById(long loanApplicantId, bool isTracking = false);

        Task<LoanApplicant> InsertAsync(LoanApplicant loanApplicant);

        Task<LoanApplicant> UpdateAsync(LoanApplicantWithAddressDto loanApplicant);

        Task<LoanApplicantSectionDto> GetAllLoanApplicantById(long loanApplicationId);

    }

}

