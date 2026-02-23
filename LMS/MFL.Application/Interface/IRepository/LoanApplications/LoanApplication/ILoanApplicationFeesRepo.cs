using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationFeesRepo : IRepository<LoanApplicationFees>
    {
        Task<LoanApplicationFeesSectionDto> GetAllLoanApplicationFeesByIdAsync(long LoanApplicationId);
        Task<LoanApplicationFees> GetLoanApplicationFeesByIdAsync(long LoanApplicationFeeId, bool isTracking);
    }
}

