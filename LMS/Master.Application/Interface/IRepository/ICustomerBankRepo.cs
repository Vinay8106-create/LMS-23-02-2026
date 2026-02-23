using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface ICustomerBankRepo : IRepository<CustomerBankDetail>
    {
        Task<CustomerBankDetail> InsertCustomerBankDetailAsync(CustomerBankDetail request);
        Task<CustomerBankDetail> UpdateCustomerBankDetailAsync(CustomerBankDto request);
        Task<CustomerBankDetail> GetCustomerBankDetailById(long customerBankDetailId, bool isTracking = false);
        Task<CustomerBankSectionDto> GetAllCustomerBankDetailById(long customerId);
    }
}
