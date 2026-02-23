using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanVehicleApplicationDetailRepo : IRepository<LoanVehicleApplicationDetail>
    {
        Task<LoanVehicleApplicationDetail> GetLoanVehicleApplicationDetailById(long loanVehicleApplicationDetailById, bool isTracking = false);
        Task<LoanVehicleApplicationDetail> InsertLoanVehicleApplicationDetail(LoanVehicleApplicationDetail request);
        Task<LoanVehicleApplicationDetail> UpdateLoanVehicleApplicationDetail(LoanVehicleApplicationDetailDto request);
    }
}