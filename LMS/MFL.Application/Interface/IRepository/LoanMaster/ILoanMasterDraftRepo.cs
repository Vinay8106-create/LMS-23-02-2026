using Galaxy.Application;
using Galaxy.Domain.Models;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application {
    public interface ILoanMasterDraftRepo : IRepository<LoanMasterDraft> {
        Task<LoanMasterDraft> GetLoanMasterDraftById(long loanMasterDraftId, bool isTracking);
        Task<User> GetLoggedInUserInformation(string LoggedInUser);

        Task<LoanMasterDraft> UpdateLoanMasterDraft(LoanMasterDraft LoanMasterDraft);
        Task<LoanMasterDraft> InsertLoanMasterDraft(LoanMasterDraft LoanMasterDraft);
    }
}
