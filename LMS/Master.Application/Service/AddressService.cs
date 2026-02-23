using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using LMS.Constants;
using LMS.Dto;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Address = Master.Domain.Address;

namespace Master.Application {

    public class AddressService : IAddressService {

        private readonly IMasterUow _iMasterUow;

        private readonly IMapper _mapper;

        public AddressService(IMasterUow masterUow, IMapper mapper) {

            _iMasterUow = masterUow;

            _mapper = mapper;

        }

        public virtual async Task<AddressDto> CopyAddress(long addressId) {

            var addressDto = await GetAddress(addressId);

            addressDto.Id = 0;

            addressDto.Version = 0;

            var options = new JsonSerializerOptions {

                DefaultIgnoreCondition = JsonIgnoreCondition.Never,

                ReferenceHandler = ReferenceHandler.IgnoreCycles,

                IgnoreReadOnlyProperties = true,

                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,

                PropertyNameCaseInsensitive = true

            };

            options.Converters.Add(new JsonStringEnumConverter());

            return await SaveAddress(addressDto);

        }

        public virtual async Task<AddressDto> CreateAddress() {

            return _mapper.Map<AddressDto>(new Address());

        }

        public virtual async Task<SuccessResponse> DeleteAddress(long addressId) {

            SuccessResponse successResponse = new SuccessResponse();

            if (addressId <= 0)

                successResponse.IsDeleted = false;

            var getAddressId = await _iMasterUow.AddressRepo.GetAddressById(addressId, true);

            if (getAddressId != null && getAddressId.Id > 0) {

                await _iMasterUow.BeginTransactionAsync();

                _iMasterUow.AddressRepo.Delete(getAddressId);

                await _iMasterUow.SaveChangesAsync();

                successResponse.IsDeleted = true;

                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iMasterUow.MessageRepo.GetMessageByNo(1011));

                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Deleted Successfully");

                await _iMasterUow.CommitTransactionAsync();

                return successResponse;

            }

            else {

                successResponse.IsDeleted = false;

                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();

                var message = (await _iMasterUow.MessageRepo.GetMessageByNo(2038));

                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);

            }

        }

        public virtual async Task<AddressDto> GetAddress(long addressId) {

            return _mapper.Map<AddressDto>(await _iMasterUow.AddressRepo.GetAddressById(addressId) ?? throw new BusinessException("Address not found"));

        }

        public virtual async Task<DDLData> GetAddressInitialData() {

            var ddlData = new DDLData();

            var mappings = new Dictionary<int, string>

            {

                {MasterConstants.Address.CountryId, "CountryDDL"},

                {MasterConstants.Address.ProvinceId, "ProvinceDDL"}

            };

            ddlData.data.AddRange(await _iMasterUow.ConfigValueRepo.LoadConfigDDLs(mappings));

            return ddlData;

        }

        public async Task<DDL> GetCountryDDL() {

            var ddl = new DDL { Key = "CountryDDL" };

            ddl.Value = await _iMasterUow.ConfigValueRepo.ConvertConfigValuesToDDLClass(MasterConstants.Address.CountryId);

            return ddl;

        }

        public virtual async Task<Data> GetFullAddress(long addressId) {

            var address = await GetAddress(addressId);

            var parts = new[]

            {

                address.Line1,

                address.Line2,

                address.ProvinceDescription,

                address.IsLandDescription,

                address.VillageDescription,

                address.LocationDescription,

                address.AreaDescription,

                address.PostBoxNo

            };

            var fullAddress = string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));

            return new Data { Value = fullAddress };

        }

        public virtual async Task<AddressDto> SaveAddress(AddressDto request) {

            if (request == null) throw new ArgumentNullException(nameof(request));

            var address = _mapper.Map<Address>(request);

            address = address.Id > 0 ? await _iMasterUow.AddressRepo.UpdateAddressAsync(request) :

                await _iMasterUow.AddressRepo.InsertAddressAsync(address);
            try {
                await _iMasterUow.SaveChangesAsync();
            }
            catch (Exception ex) {
                throw ex;
            }

            return _mapper.Map<AddressDto>(address);

        }

        public virtual async Task<AddressDto> UpdateAddress(long addressId, AddressDto updateAddress) {

            var addressDto = await GetAddress(addressId);

            _mapper.Map(updateAddress, addressDto);

            return await SaveAddress(addressDto);

        }

    }

}

