using Finance.Domain;
using Galaxy.Application;
using Galaxy.Domain.Models;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IReceiptRepo : IRepository<Receipt>
    {
        Task<User> GetUserByUserLoginId(string currentUser);
        Task<string> ValidateLoginUser(Receipt receipt);
        Task<Receipt> InsertAsync(Receipt receipt);
        Task<Receipt> UpdateAsync(ReceiptDto request);
        Task InsertReceiptStatusHistory(Receipt entity);
    }
}
