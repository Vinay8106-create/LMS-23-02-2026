using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterCheckListDraftRepo : IRepository<LoanMasterCheckListDraft>
    {
        Task<LoanMasterCheckListDraft> GetLoanMasterCheckListDraftById(long loanMasterDraftId, bool isTracking = false);
        Task<LoanMasterCheckListDraftSectionDto> GetAllLoanMasterCheckListDraftById(long loanMasterDraftId);
    }
}
