using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanAgricultureApplicationDetailRepo : IRepository<LoanAgricultureApplicationDetail>
    {
        Task<LoanAgricultureApplicationDetail> GetLoanAgricultureApplicationDetailById(long loanAgricultureApplicationDetailById, bool isTracking = false);
        Task<LoanAgricultureApplicationDetail> InsertLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetail request);
        Task<LoanAgricultureApplicationDetail> UpdateLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetailDto request);
    }
}