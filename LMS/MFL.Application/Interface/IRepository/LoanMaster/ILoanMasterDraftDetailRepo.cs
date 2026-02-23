using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDraftDetailRepo : IRepository<LoanMasterDraftDetail>
    {
        Task<LoanMasterDraftDetail> GetLoanMasterDraftDetailById(long loanMasterDraftId, bool isTracking = false);
        Task<LoanMasterDraftDetailSectionDto> GetAllLoanMasterDraftDetailById(long loanMasterDraftId);
    }
}
