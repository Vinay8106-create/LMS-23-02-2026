using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterAmountTypeDraftRepo : IRepository<LoanMasterAmountTypeDraft>
    {
        Task<LoanMasterAmountTypeDraft> GetLoanMasterAmountTypeDraftById(long loanMasterAmountTypeDraftId, bool isTracking = false);
        Task<LoanMasterAmountTypeDraftSectionDto> GetAllLoanMasterAmountTypeDraftById(long loanMasterDraftId);
    }
}
