using Galaxy.Application;
using LMS.Dto;
using LoanMasterModule.Domain;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public interface ILoanMasterDocumentRepo : IRepository<LoanMasterDocument>
    {
        Task<LoanMasterDocument> GetLoanMasterDocumentById(long loanMasterId, bool isTracking = false);
        Task<LoanMasterDocumentSectionDto> GetAllLoanMasterDocumentById(long loanMasterId);   
    }
}
