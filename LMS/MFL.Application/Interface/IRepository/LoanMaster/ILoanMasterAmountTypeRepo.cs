using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterAmountTypeRepo : IRepository<LoanMasterAmountType>
    {
        Task<LoanMasterAmountType> GetLoanMasterAmountTypeById(long loanMasterId, bool isTracking = false);
        Task<LoanMasterAmountTypeSectionDto> GetAllLoanMasterAmountTypeById(long loanMasterAmountTypeId);
    }
}
