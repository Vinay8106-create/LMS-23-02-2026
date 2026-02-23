using Galaxy.Application;
using LMS.Dto;
using Master.Domain;

namespace Master.Application
{

    public interface IAddressRepo : IRepository<Address>
    {
        Task<Address> InsertAddressAsync(Address address);

        Task<Address> UpdateAddressAsync(AddressDto request);

        Task<Address> GetAddressById(long AddressId, bool isTracking = false);

    }

}

