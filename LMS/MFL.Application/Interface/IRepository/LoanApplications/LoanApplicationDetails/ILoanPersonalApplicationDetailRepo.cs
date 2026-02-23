using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanPersonalApplicationDetailRepo : IRepository<LoanPersonalApplicationDetail>
    {
        Task<LoanPersonalApplicationDetail> GetLoanPersonalApplicationDetailById(long loanPersonalApplicationDetailById, bool isTracking = false);
        Task<LoanPersonalApplicationDetail> InsertLoanPersonalApplicationDetail(LoanPersonalApplicationDetail request);
        Task<LoanPersonalApplicationDetail> UpdateLoanPersonalApplicationDetail(LoanPersonalApplicationDetailDto request);
    }
}