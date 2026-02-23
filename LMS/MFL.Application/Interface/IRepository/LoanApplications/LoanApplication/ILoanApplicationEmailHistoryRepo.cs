using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationEmailHistoryRepo : IRepository<LoanApplicationEmailHistory>
    {

    }
}