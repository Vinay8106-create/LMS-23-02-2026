using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanEducationApplicationDetailRepo : IRepository<LoanEducationApplicationDetail>
    {
        Task<LoanEducationApplicationDetail> GetLoanEducationApplicationDetailById(long loanEducationApplicationDetailId, bool isTracking = false);
        Task<LoanEducationApplicationDetail> InsertLoanEducationApplicationDetail(LoanEducationApplicationDetail request);
        Task<LoanEducationApplicationDetail> UpdateLoanEducationApplicationDetail(LoanEducationApplicationDetailDto request);
    }
}