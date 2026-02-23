using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface ICustomerRepo : IRepository<Customer>
    {
        Task<Customer> InsertCustomer(Customer request);
        Task<Customer> UpdateCustomer(CustomerDto request);
        Task<Customer> GetCustomerById(long customerId, bool isTracking = false);
        Task<string> GenerateCustomerReferenceNo();
        Task<Customer> GetAlreadyExist(string contactNo, string emailId);
    }
}