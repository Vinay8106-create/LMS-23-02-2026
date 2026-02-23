using Galaxy.Dto;
using LMS.Dto;

namespace Master.Application
{
    public interface ICustomerService
    {
        Task<DDLData> GetCustomerInitialDataAsync();
        Task<CustomerSearch> GetCustomerSearch();
        Task<SearchResult<CustomerSearchResults>> SearchCustomer(CustomerSearch request);
        Task<CustomerDto> GetCustomerByIdAsync(long customerId);
        Task<CustomerDto> CreateCustomer();
        Task<CustomerDto> SaveCustomerAsync(CustomerDto request);
        Task<CustomerAddressDto> SaveCustomerAddressAsync(CustomerAddressDto request);
        Task<CustomerBankDto> GetCustomerBankByCustomerBankId(long customerBankId);
        Task<CustomerBankSectionDto> GetAllCustomerBankByCustomerId(long customerId);
        Task<CustomerBankDto> CreateCustomerBank();
        Task<CustomerBankDto> SaveCustomerBankAsync(CustomerBankDto request);
        Task<SuccessResponse> DeleteCustomerBankByCustomerId(long customerBankId);
        Task GetCustomerInfoByCustomerId();
    }
}
