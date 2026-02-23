using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDocumentDraftRepo : IRepository<LoanMasterDocumentDraft>
    {
        Task<LoanMasterDocumentDraft> GetLoanMasterDocumentDraftById(long loanMasterDocumentDraftId, bool isTracking = false);
        Task<LoanMasterDocumentDraftSectionDto> GetAllLoanMasterDocumentDraftById(long loanMasterDraftId);
    }
}
