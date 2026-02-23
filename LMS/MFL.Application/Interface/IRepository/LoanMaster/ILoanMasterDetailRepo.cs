using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDetailRepo : IRepository<LoanMasterDetail>
    {
        Task<LoanMasterDetail> GetLoanMasterDetailById(long loanMasterDetailId, bool isTracking = false);
        Task<LoanMasterDetailSectionDto> GetAllLoanMasterDetailById(long loanMasterId);
    }
}
