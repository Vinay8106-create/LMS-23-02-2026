using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanBusinessApplicationDetailRepo : IRepository<LoanBusinessApplicationDetail>
    {
        Task<LoanBusinessApplicationDetail> GetLoanBusinessApplicationDetailById(long loanBusinessApplicationDetailById, bool isTracking = false);
        Task<LoanBusinessApplicationDetail> InsertLoanBusinessApplicationDetail(LoanBusinessApplicationDetail request);
        Task<LoanBusinessApplicationDetail> UpdateLoanBusinessApplicationDetail(LoanBusinessApplicationDetailDto request);
    }
}