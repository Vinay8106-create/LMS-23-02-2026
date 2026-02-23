using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanHousingApplicationDetailRepo : IRepository<LoanHousingApplicationDetail>
    {
        Task<LoanHousingApplicationDetail> GetLoanHousingApplicationDetailById(long loanHousingApplicationDetailById, bool isTracking = false);
        Task<LoanHousingApplicationDetail> InsertLoanHousingApplicationDetail(LoanHousingApplicationDetail request);
        Task<LoanHousingApplicationDetail> UpdateLoanHousingApplicationDetail(LoanHousingApplicationDetailDto request);
    }
}