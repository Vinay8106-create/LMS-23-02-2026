using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterFeeDraftRepo : IRepository<LoanMasterFeeDraft>
    {
        Task<LoanMasterFeeDraft> GetLoanMasterFeeDraftById(long loanMasterDraftId, bool isTracking = false);
        Task<LoanMasterFeeDraftSectionDto> GetAllLoanMasterFeeDraftById(long loanMasterFeeDraftId);
    }
}
