using Galaxy.Dto;

using LMS.Dto;

namespace Master.Application

{

    public interface IAddressService

    {

        Task<DDL> GetCountryDDL();

        Task<DDLData> GetAddressInitialData();

        Task<AddressDto> CreateAddress();

        Task<AddressDto> SaveAddress(AddressDto address);

        Task<AddressDto> GetAddress(long addressId);

        Task<SuccessResponse> DeleteAddress(long addressId);

        Task<AddressDto> UpdateAddress(long destinationAddressId, AddressDto SourceAddress);

        Task<AddressDto> CopyAddress(long sourceAddressId);

        Task<Data> GetFullAddress(long addressId);

    }

}

