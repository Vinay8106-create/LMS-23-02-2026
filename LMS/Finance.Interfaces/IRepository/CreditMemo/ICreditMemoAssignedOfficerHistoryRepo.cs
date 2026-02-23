using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoAssignedOfficerHistoryRepo : IRepository<CreditMemoAssignedOfficerHistory>
    {
        Task<AssignedOfficerSection> GetAllCreditMemoAssignedOfficerHistoryById(long creditMemoId);
    }
}
