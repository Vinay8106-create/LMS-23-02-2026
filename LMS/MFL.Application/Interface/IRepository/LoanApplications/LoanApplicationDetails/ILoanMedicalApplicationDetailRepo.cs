using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMedicalApplicationDetailRepo : IRepository<LoanMedicalApplicationDetail>
    {
        Task<LoanMedicalApplicationDetail> GetLoanMedicalApplicationDetailById(long loanMedicalApplicationDetailById, bool isTracking = false);
        Task<LoanMedicalApplicationDetail> InsertLoanMedicalApplicationDetail(LoanMedicalApplicationDetail request);
        Task<LoanMedicalApplicationDetail> UpdateLoanMedicalApplicationDetail(LoanMedicalApplicationDetailDto request);
    }
}