using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using Master.Domain;
using System.Net;

namespace Master.Application
{
    public class CustomerService : ICustomerService
    {
        private readonly IMasterUow _iMasterUow;
        private readonly IMapper _mapper;
        private readonly IAddressService _iAddressService;
        private readonly IBankService _iBankService;
        public CustomerService(IMasterUow iMasterUow, IMapper mapper, IAddressService addressService, IBankService bankService)
        {
            _iMasterUow = iMasterUow;
            _mapper = mapper;
            _iAddressService = addressService;
            _iBankService = bankService;
        }

        public async Task<DDLData> GetCustomerInitialDataAsync()
        {
            Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
            {
                {CommonConstants.Status.Id,"DDLStatus"},
                {CommonConstants.Gender.Id,"DDLGender"},
                {MasterConstants.Customer.MaritalStatusId,"DDLMaritalStatus"},
                {MasterConstants.CustomerBankDetail.AccountTypeId,"DDLAccountType"},
                {MasterConstants.Address.ProvinceId,"DDLProvince"},
                {MasterConstants.Address.IsLandId,"DDLIsLand"},
                {MasterConstants.Address.VillageId,"DDLVillage"},
                {MasterConstants.Address.LocationId,"DDLLocation"},
                {MasterConstants.Address.AreaId,"DDLArea"},

            };
            return new DDLData { data = await _iMasterUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping) };
        }

        public virtual async Task<CustomerSearch> GetCustomerSearch()
        {
            return new CustomerSearch();
        }

        public async Task<SearchResult<CustomerSearchResults>> SearchCustomer(CustomerSearch request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));
            if (string.IsNullOrEmpty(request.OrderByColumnName))
                request.OrderByColumnName = nameof(CustomerSearchResults.CustomerId);
            var result = await _iMasterUow.CustomerSearchRepo.SearchAsync(request);
            if (result != null)
            {
                result.Msg ??= new AppMessage();
                result.Msg.InfoMessage = result.TotalCount > 0
                    ? _mapper.Map(await _iMasterUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                    : _mapper.Map(await _iMasterUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                return result;
            }
            return new SearchResult<CustomerSearchResults>();
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(long customerId)
        {
            return _mapper.Map<CustomerDto>(await _iMasterUow.CustomerRepo.GetCustomerById(customerId));
        }

        public async Task<CustomerDto> CreateCustomer()
        {
            return new CustomerDto()
            {
                FirstName = string.Empty,
                LastName = string.Empty,
                ContactNo = string.Empty,
                StatusValue = CommonConstants.Status.Active,
                GenderValue = string.Empty,
                MaritalStatusValue = string.Empty
            };
        }

        public async Task<CustomerDto> SaveCustomerAsync(CustomerDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(CustomerDto));
            var customer = _mapper.Map<Customer>(request);
            customer.ValidateMandatoryFields();
            if (customer.HasError)
                throw new BusinessException(customer.errorMsgList.Select(x => x.Msg).ToList(), HttpStatusCode.BadRequest);
            var existingCustomer = await _iMasterUow.CustomerRepo.GetAlreadyExist(request.ContactNo, request.EmailId);
            if (existingCustomer.Id > 0)
                throw new BusinessException("Customer already exists with the same Contact Number or Email Id.", HttpStatusCode.BadRequest);
            customer = customer.Id > 0 ? await _iMasterUow.CustomerRepo.UpdateCustomer(request) : await _iMasterUow.CustomerRepo.InsertCustomer(customer);
            await _iMasterUow.SaveChangesAsync();
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerAddressDto> SaveCustomerAddressAsync(CustomerAddressDto request)
        {
            var savedAddress = await _iAddressService.SaveAddress(request.Address);
            var customer = await _iMasterUow.CustomerRepo.GetCustomerById(request.CustomerId, true);
            var addressId = request.isResidential ? customer.ResidentialAddressId = savedAddress.Id : customer.PermanentAddressId = savedAddress.Id;
            await _iMasterUow.SaveChangesAsync();
            request.Address = _mapper.Map<AddressDto>(savedAddress);
            return request;
        }

        public async Task<CustomerBankDto> GetCustomerBankByCustomerBankId(long customerBankId)
        {
            return _mapper.Map<CustomerBankDto>(await _iMasterUow.CustomerBankRepo.GetCustomerBankDetailById(customerBankId));
        }

        public async Task<CustomerBankSectionDto> GetAllCustomerBankByCustomerId(long customerId)
        {
            return await _iMasterUow.CustomerBankRepo.GetAllCustomerBankDetailById(customerId) ?? throw new BusinessException("Id not found");
        }

        public async Task<CustomerBankDto> CreateCustomerBank()
        {
            return new CustomerBankDto()
            {
                AccountTypeValue = string.Empty,
                StartDate = DateTime.UtcNow,
                AccountNo = string.Empty,
                Bank = await _iBankService.CreateBank()
            };
        }

        public async Task<CustomerBankDto> SaveCustomerBankAsync(CustomerBankDto request)
        {
            if (request == null) throw new ArgumentNullException(nameof(CustomerBankDto));
            var customerBankDetail = _mapper.Map<CustomerBankDetail>(request);
            var bank = _mapper.Map<Bank>(request.Bank);
            bank.ValidateMandatoryFields();
            var savedBank = await _iBankService.SaveBankAsync(request.Bank);
            customerBankDetail = customerBankDetail.Id > 0 ? await _iMasterUow.CustomerBankRepo.UpdateCustomerBankDetailAsync(request) : await _iMasterUow.CustomerBankRepo.InsertCustomerBankDetailAsync(customerBankDetail);
            customerBankDetail.BankId = savedBank.Id;
            await _iMasterUow.SaveChangesAsync();
            var response = _mapper.Map<CustomerBankDto>(customerBankDetail);
            response.Bank = _mapper.Map<BankDto>(savedBank);
            return response;
        }

        public async Task<SuccessResponse> DeleteCustomerBankByCustomerId(long customerBankId)
        {
            SuccessResponse successResponse = new SuccessResponse();
            if (customerBankId <= 0)
                successResponse.IsDeleted = false;
            var customerBank = await _iMasterUow.CustomerBankRepo.GetCustomerBankDetailById(customerBankId, true);
            if (customerBank != null && customerBank.Id > 0)
            {
                await _iMasterUow.BeginTransactionAsync();
                _iMasterUow.CustomerBankRepo.Delete(customerBank);
                await _iMasterUow.SaveChangesAsync();
                successResponse.IsDeleted = true;
                successResponse.Msg.InfoMessage = _mapper.Map<uMessageDto>(await _iMasterUow.MessageRepo.GetMessageByNo(1012));
                successResponse.Msg.InfoMessage.Msg = string.Format(successResponse.Msg.InfoMessage.Msg, "Customer Bank");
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

        public async Task GetCustomerInfoByCustomerId()
        {
            return;
        }
    }
}
