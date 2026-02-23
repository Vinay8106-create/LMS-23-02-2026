using Galaxy.Application;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterRepo : IRepository<LoanMaster>
    {
        Task<LoanMaster> SaveLoanMasterWithChilds(LoanMaster loanMaster);
        Task<LoanMaster> GetLoanMasterById(long loanMasterId, bool isTracking = false);
        Task<LoanMasterDetail?> GetLoanMasterByLoanTypeValue(string request);
    }
}
