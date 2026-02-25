using Finance.Domain;
using Galaxy.Application;
using Galaxy.Domain.Models;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRefundRequestRepo : IRepository<RefundRequest>
    {
        Task<RefundRequest> InsertRefundRequest(RefundRequest refundRequest);
        Task<RefundRequest> UpdateRefundRequest(RefundRequestDto refundRequestDto);
        Task<User> GetLoggedInUserInformation(string LoggedInUser);
    }
}
