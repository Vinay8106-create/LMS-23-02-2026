using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using Master.Domain;
using System.Net;

namespace Master.Application
{
    public class VendorService : IVendorService
    {
        private readonly IMasterUow _iMasterUow;
        private readonly IMapper _mapper;
        private readonly IAddressService _iAddressService;
        private readonly IBankService _iBankService;
        public VendorService(IMasterUow iMasterUow, IMapper mapper, IAddressService iAddressService, IBankService iBankService)
        {
            _iMasterUow = iMasterUow;
            _mapper = mapper;
            _iAddressService = iAddressService;
            _iBankService = iBankService;
        }

        public async Task<DDLData> GetVendorInitialDataAsync()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
            {
                {CommonConstants.Status.Id,"DDLStatus"},
                {MasterConstants.Vendor.VendorTypeId,"DDLVendorType"},
                {MasterConstants.Vendor.VendorSubTypeId,"DDLVendorSubType"},
                {MasterConstants.VendorBankDetail.AccountTypeId,"DDLAccountType"},
                {MasterConstants.VendorContact.DesignationId,"DDLDesignation"},
                {MasterConstants.Address.ProvinceId,"DDLProvince"},
                {MasterConstants.Address.IsLandId,"DDLIsLand"},
                {MasterConstants.Address.VillageId,"DDLVillage"},
                {MasterConstants.Address.LocationId,"DDLLocation"},
                {MasterConstants.Address.AreaId,"DDLArea"},
            };
            return new DDLData { data = await _iMasterUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }

        public async Task<VendorSearch> GetVendorSearch()
        {
            return new VendorSearch()
            {
                VendorRefNo = string.Empty,
                VendorName = string.Empty,
                ContactNo = string.Empty,
                EmailId = string.Empty,
                TinNumber = string.Empty,
                WebSite = string.Empty,
                Status = string.Empty,
                VendorType = string.Empty,
                VendorSubType = string.Empty,
            };
        }

        public async Task<SearchResult<VendorSearchResults>> SearchVendor(VendorSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            if (string.IsNullOrEmpty(request.OrderByColumnName))
                request.OrderByColumnName = nameof(VendorSearchResults.VendorId);
            var result = await _iMasterUow.VendorSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();
                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _iMasterUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _iMasterUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }
            return new SearchResult<VendorSearchResults>();
        }

        public async Task<VendorDto> GetVendorById(long vendorId)
        {
            return _mapper.Map<VendorDto>(await _iMasterUow.VendorRepo.GetVendorByIdAsync(vendorId));
        }

        public async Task<VendorDto> CreateVendor()
        {
            return new VendorDto()
            {
                VendorName = string.Empty,
                VendorRefNo = string.Empty,
                VendorTypeValue = string.Empty,
                VendorSubTypeValue = string.Empty,
                StatusValue = CommonConstants.Status.Active,
                ContactNo = string.Empty,
                TinNumber = string.Empty,
                Address = new AddressDto()
                {
                    Line1 = string.Empty,
                    Line2 = string.Empty,
                    ProvinceValue = string.Empty,
                    IsLandValue = string.Empty,
                    VillageValue = string.Empty,
                    LocationValue = string.Empty
                }
            };
        }

        public async Task<VendorDto> SaveVendorAsync(VendorDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(LoanApplicantWithAddressDto));
            var vendor = _mapper.Map<Vendor>(request);
            vendor.ValidateMandatoryFields();
            var address = _mapper.Map<Address>(request.Address);
            address.ValidateMandatoryFields(baseValidation: true);
            if (vendor.HasError)
                throw new BusinessException(vendor.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            if (address.HasError)
                throw new BusinessException(address.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            var existingVendor = await _iMasterUow.VendorRepo.GetAlreadyExist(request.ContactNo, request.EmailId, request.Website, request.TinNumber);
            if (existingVendor.Id > 0)
                throw new BusinessException("Vendor already exists with the same ContactNumber or EmailId or WebSite or TinNumber", HttpStatusCode.BadRequest);
            var savedAddress = await _iAddressService.SaveAddress(request.Address);
            vendor = vendor.Id > 0 ? await _iMasterUow.VendorRepo.UpdateVendorAsync(request) : await _iMasterUow.VendorRepo.InsertVendorAsync(vendor);
            vendor.AddressId = savedAddress.Id;
            await _iMasterUow.SaveChangesAsync();
            var response = _mapper.Map<VendorDto>(vendor);
            response.Address = _mapper.Map<AddressDto>(savedAddress);
            return response;
        }

        public async Task<VendorContactDto> GetVendorContactById(long vendorContactId)
        {
            return _mapper.Map<VendorContactDto>(await _iMasterUow.VendorContactRepo.GetVendorContactByIdAsync(vendorContactId));
        }

        public async Task<VendorContactSectionDto> GetAllVendorContactByIdAsync(long vendorId)
        {
            return _mapper.Map<VendorContactSectionDto>(await _iMasterUow.VendorContactRepo.GetAllVendorContactByIdAsync(vendorId) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound));
        }

        public async Task<VendorContactDto> CreateVendorContact()
        {
            return new VendorContactDto()
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                DesignationValue = string.Empty,
                EffectiveDate = DateTime.UtcNow,
                ContactNo = string.Empty,
                EmailId = string.Empty,
                StatusValue = CommonConstants.Status.Active
            };
        }

        public async Task<VendorContactDto> SaveVendorContactAsync(VendorContactDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(VendorContactDto));
            var vendorContact = _mapper.Map<VendorContact>(request);
            vendorContact.ValidateMandatoryFields();
            if (vendorContact.HasError)
                throw new BusinessException(vendorContact.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            vendorContact = vendorContact.Id > 0 ? await _iMasterUow.VendorContactRepo.UpdateVendorContactAsync(request) : await _iMasterUow.VendorContactRepo.InsertVendorContactAsync(vendorContact);
            await _iMasterUow.SaveChangesAsync();
            return _mapper.Map<VendorContactDto>(vendorContact);
        }

        public async Task<SuccessResponse> DeleteVendorContactAsync(long vendorContactId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (vendorContactId <= 0)
                successResponse.IsDeleted = false;
            var vendorContact = await _iMasterUow.VendorContactRepo.GetVendorContactByIdAsync(vendorContactId, true);
            if (vendorContact != null && vendorContact.Id > 0)
            {
                await _iMasterUow.BeginTransactionAsync();
                _iMasterUow.VendorContactRepo.Delete(vendorContact);
                await _iMasterUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iMasterUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Vendor Contact");
                await _iMasterUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iMasterUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }

        public async Task<VendorBankDetailDto> GetVendorBankDetailById(long vendorBankId)
        {
            return _mapper.Map<VendorBankDetailDto>(await _iMasterUow.VendorBankDetailRepo.GetVendorBankDetailByIdAsync(vendorBankId));
        }

        public async Task<VendorBankDetailSectionDto> GetAllVendorBankDetailByIdAsync(long vendorId)
        {
            return _mapper.Map<VendorBankDetailSectionDto>(await _iMasterUow.VendorBankDetailRepo.GetAllVendorBankDetailByIdAsync(vendorId) ?? throw new BusinessException("Id not found", HttpStatusCode.NotFound));
        }

        public async Task<VendorBankDetailDto> CreateVendorBankDetail()
        {
            return new VendorBankDetailDto()
            {
                AccountTypeValue = string.Empty,
                StartDate = DateTime.UtcNow,
                AccountNo = string.Empty,
                Bank = await _iBankService.CreateBank()
            };
        }

        public async Task<VendorBankDetailDto> SaveVendorBankDetailAsync(VendorBankDetailDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(VendorBankDetailDto));
            var vendorBankDetail = _mapper.Map<VendorBankDetail>(request);
            vendorBankDetail.ValidateMandatoryFields();
            var bank = _mapper.Map<Bank>(request.Bank);
            bank.ValidateMandatoryFields();
            var savedBank = await _iBankService.SaveBankAsync(request.Bank);
            vendorBankDetail = vendorBankDetail.Id > 0 ? await _iMasterUow.VendorBankDetailRepo.UpdateVendorBankDetailAsync(request) : await _iMasterUow.VendorBankDetailRepo.InsertVendorBankDetailAsync(vendorBankDetail);
            vendorBankDetail.BankId = savedBank.Id;
            await _iMasterUow.SaveChangesAsync();
            var response = _mapper.Map<VendorBankDetailDto>(vendorBankDetail);
            response.Bank = _mapper.Map<BankDto>(savedBank);
            return response;
        }

        public async Task<SuccessResponse> DeleteVendorBankDetailAsync(long vendorBankId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (vendorBankId <= 0)
                successResponse.IsDeleted = false;
            var vendorBankDetail = await _iMasterUow.VendorBankDetailRepo.GetVendorBankDetailByIdAsync(vendorBankId, true);
            if (vendorBankDetail != null && vendorBankDetail.Id > 0)
            {
                await _iMasterUow.BeginTransactionAsync();
                _iMasterUow.VendorBankDetailRepo.Delete(vendorBankDetail);
                await _iMasterUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iMasterUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "vendor Bank Detail");
                await _iMasterUow.CommitTransactionAsync();
                return successResponse;
            }
            else
            {
                successResponse.IsDeleted = false;
                successResponse.Msg.ErrorMessage ??= new List<uMessageDto>();
                var message = (await _iMasterUow.MessageRepo.GetMessageByNo(2038));
                throw new BusinessException(message.Msg, HttpStatusCode.BadRequest);
            }
        }
    }
}
