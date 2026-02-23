using Galaxy.Application;
using Galaxy.Domain.Models;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationRepo : IRepository<LoanApplication>
    {
        Task<LoanApplication> GetLoanApplicationById(long loanApplicationId, bool isTracking);
        Task<string> GenerateLoanApplicationReferenceNo();
        Task<User> GetLoggedInUserInformation(string LoggedInUser);
        Task<List<LoanMasterFee>> GetLoanApplicationFeesAsync(LoanApplication loanApplication);
        Task<List<LoanMasterDocument>> GetLoanApplicationDocumentsAsync(LoanApplication loanApplication);
        Task<List<LoanMasterCheckList>> GetLoanApplicationCheckListsAsync(LoanApplication loanApplication);
        Task<List<LoanMasterAmountType>> GetLoanApplicationAmountTypesAsync(LoanApplication loanApplication);
        Task<LoanApplication> UpdateLoanApplication(LoanApplication loanApplication);
        Task<LoanApplicationSectionDto> GetAllLoanApplicationByApplicationId(List<long> applicationIds);
        Task<LoanApplicationDto> GetLoanApplicationWithLoanMasterDetailsById(long applicationId);
    }
}
