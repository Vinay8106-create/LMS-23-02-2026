using Galaxy.Application;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanEligibilityCustomerRepo : IRepository<LoanEligibilityCustomer>
    {
        Task<LoanEligibilityCheck> GetCustomerWithEligibilityCheck(long loanEligibilityCustomerId);
    }
}