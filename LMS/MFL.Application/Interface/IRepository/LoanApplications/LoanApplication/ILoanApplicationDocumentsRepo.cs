using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanApplicationDocumentsRepo : IRepository<LoanApplicationDocuments>
    {
        Task<LoanApplicationDocuments> GetLoanApplicationDocumentById(long loanApplicationDocumentId, bool isTracking);
        Task<LoanApplicationDocumentsSectionDto> GetAllLoanApplicationDocumentsByIdAsync(long LoanApplicationId);
    }
}

