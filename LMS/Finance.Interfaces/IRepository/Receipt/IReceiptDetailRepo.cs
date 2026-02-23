using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IReceiptDetailRepo : IRepository<ReceiptDetail>
    {
        Task<ReceiptDetails> GetReceiptDetailsByReceiptIdAsync(long Id);
    }
}
