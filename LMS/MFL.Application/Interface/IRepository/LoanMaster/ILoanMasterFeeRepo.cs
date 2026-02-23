using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterFeeRepo : IRepository<LoanMasterFee>
    {
        Task<LoanMasterFee> GetLoanMasterFeeById(long loanMasterFeeId, bool isTracking = false); 
        Task<LoanMasterFeeSectionDto> GetAllLoanMasterFeeById(long loanMasterId);
    }
}
