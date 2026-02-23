using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICashCounterAssignedOfficerHistoryRepo : IRepository<CashCounterAssignedOfficerHistory>
    {
        Task<AssignedOfficerSectionDto> GetCashCounterAssignedOfficerHistoryByCashCounterId(long cashCounterId);
    }
}
