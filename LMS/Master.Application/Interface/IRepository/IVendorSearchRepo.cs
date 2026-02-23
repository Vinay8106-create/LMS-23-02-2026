using Galaxy.Application.Repo;
using LMS.Dto;
using Master.Domain;
namespace Master.Application
{
    public interface IVendorSearchRepo : ISearchRepo<Vendor, VendorSearch, VendorSearchResults, VendorSearchCombined>
    {
    }
}
