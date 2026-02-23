using Galaxy.Application.Repo;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{
    public interface ICustomerSearchRepo : ISearchRepo<Customer, CustomerSearch, CustomerSearchResults, CustomerSearchCombined>
    {
    }
}