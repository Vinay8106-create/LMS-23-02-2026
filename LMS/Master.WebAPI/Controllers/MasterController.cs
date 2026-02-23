using Galaxy.Dto;
using LMS.Dto;
using Master.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Master.WebAPI
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class MasterController : ControllerBase
    {
        private readonly IAddressService _addressService;
        private readonly IPhotoFileService _photoFileService;
        private readonly IDocumentFileService _DocumentFileService;
        private readonly ICustomerService _iCustomerService;
        private readonly IBankService _iBankService;
        private readonly IVendorService _iVendorService;

        public MasterController(IAddressService addressService, IPhotoFileService photoFileService, IDocumentFileService DocumentFileService, ICustomerService iCustomerService, IBankService iBankService, IVendorService iVendorService)
        {
            _addressService = addressService;
            _photoFileService = photoFileService;
            _DocumentFileService = DocumentFileService;
            _iCustomerService = iCustomerService;
            _iBankService = iBankService;
            _iVendorService = iVendorService;

        }

        #region Address

        [HttpGet("GetCountryDDL")]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetCountryDDL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDL))]
        public async Task<IActionResult> GetCountryDDL()
        {
            return this.Ok(await _addressService.GetCountryDDL());
        }

        [HttpGet("GetAddress")]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddressDto))]
        public async Task<IActionResult> GetAddress([FromQuery] long addressId)
        {
            return this.Ok(await _addressService.GetAddress(addressId));
        }

        [HttpGet("GetFullAddress")]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetFullAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Data))]
        public async Task<IActionResult> GetFullAddress([FromQuery] long addressId)
        {
            return this.Ok(await _addressService.GetFullAddress(addressId));
        }

        [HttpGet("CreateAddress")]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "CreateAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddressDto))]
        public async Task<IActionResult> CreateAddress()
        {
            return this.Ok(await _addressService.CreateAddress());
        }

        [HttpPost("SaveAddress")]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "SaveAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddressDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SaveAddress(AddressDto request)
        {
            return this.Ok(await _addressService.SaveAddress(request));
        }

        #endregion

        #region Photo File

        [HttpGet("CreatePhotoFile")]
        [SwaggerOperation(Tags = new[] { "PhotoFile" }, Summary = "CreatePhotoFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PhotoFileDto))]
        public async Task<IActionResult> CreatePhotoFile()
        {
            return this.Ok(await _photoFileService.CreatePhotoFile());
        }

        [HttpGet("GetPhotoFile")]
        [SwaggerOperation(Tags = new[] { "PhotoFile" }, Summary = "GetPhotoFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PhotoFileDto))]
        public async Task<IActionResult> GetPhotoFile([FromQuery] long photoFileId)
        {
            return this.Ok(await _photoFileService.GetPhotoFile(photoFileId));
        }

        [HttpGet("ViewOrDownloadPhotoFile")]
        [SwaggerOperation(Tags = new[] { "PhotoFile" }, Summary = "ViewOrDownloadPhotoFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        public async Task<IActionResult> ViewOrDownloadPhotoFile([FromQuery] long photoFileId)
        {
            var ByteResponse = await _photoFileService.ViewOrDownloadPhotoFile(photoFileId);
            if (ByteResponse is null)
                return this.BadRequest("ByteResponse is null.");
            return this.Ok(ByteResponse);
        }

        #endregion

        #region Document File

        [HttpPost("GetDocumentFile")]
        [SwaggerOperation(Tags = new[] { "DocumentFile" }, Summary = "GetDocumentFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DocumentFileDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDocumentFile(long documentFileDtoId)
        {
            return this.Ok(await _DocumentFileService.GetDocumentFile(documentFileDtoId));
        }


        [HttpPost("SaveDocument")]
        [SwaggerOperation(Tags = new[] { "DocumentFile" }, Summary = "SaveDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DocumentFileDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SaveDocumentFile(DocumentFileDto request)
        {
            return this.Ok(await _DocumentFileService.SaveDocumentFile(request));
        }


        [HttpPost("DeleteDocument")]
        [SwaggerOperation(Tags = new[] { "DocumentFile" }, Summary = "DeleteDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DocumentFileDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> DeleteDocumentFile(long documentFileId)
        {
            return this.Ok(await _DocumentFileService.DeleteDocumentFile(documentFileId));
        }

        #endregion

        #region Customer

        [HttpGet("GetCustomerInitialData")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "GetCustomerInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetCustomerInitialData()
        {
            return this.Ok(await _iCustomerService.GetCustomerInitialDataAsync());
        }

        [HttpGet("GetCustomerSearch")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "GetCustomerSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerSearch))]
        public async Task<IActionResult> GetCustomerSearch()
        {
            return this.Ok(await _iCustomerService.GetCustomerSearch());
        }

        [HttpPost("SearchCustomer")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "SearchCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CustomerSearchResults>))]
        public async Task<IActionResult> SearchCustomer(CustomerSearch request)
        {
            return this.Ok(await _iCustomerService.SearchCustomer(request));
        }

        [HttpGet("GetCustomer")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "GetCustomerById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerDto))]
        public async Task<IActionResult> GetCustomerById([FromQuery] long customerId)
        {
            return this.Ok(await _iCustomerService.GetCustomerByIdAsync(customerId));
        }

        [HttpGet("CreateCustomer")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "CreateCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerDto))]
        public async Task<IActionResult> CreateCustomer()
        {
            return this.Ok(await _iCustomerService.CreateCustomer());
        }

        [HttpPost("SaveCustomer")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "SaveCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerDto))]
        public async Task<IActionResult> SaveCustomer(CustomerDto request)
        {
            return this.Ok(await _iCustomerService.SaveCustomerAsync(request));
        }

        [HttpPost("SaveCustomerAddress")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "SaveCustomerAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerAddressDto))]
        public async Task<IActionResult> SaveCustomerAddress(CustomerAddressDto request)
        {
            return this.Ok(await _iCustomerService.SaveCustomerAddressAsync(request));
        }


        #endregion

        #region Bank

        [HttpGet("GetBank")]
        [SwaggerOperation(Tags = new[] { "Bank" }, Summary = "GetBankById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankDto))]
        public async Task<IActionResult> GetBankById([FromQuery] long bankId)
        {
            return this.Ok(await _iBankService.GetBankByIdAsync(bankId));
        }

        [HttpGet("CreateBank")]
        [SwaggerOperation(Tags = new[] { "Bank" }, Summary = "CreateBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankDto))]
        public async Task<IActionResult> CreateBank()
        {
            return this.Ok(await _iBankService.CreateBank());
        }

        [HttpPost("SaveBank")]
        [SwaggerOperation(Tags = new[] { "Bank" }, Summary = "SaveBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankDto))]
        public async Task<IActionResult> SaveBank(BankDto request)
        {
            return this.Ok(await _iBankService.SaveBankAsync(request));
        }

        [HttpDelete("DeleteBank")]
        [SwaggerOperation(Tags = new[] { "Bank" }, Summary = "DeleteBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteBank([FromQuery] long bankId)
        {
            return this.Ok(await _iBankService.DeleteBankAsync(bankId));
        }

        [HttpGet("GetCustomerBank")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "GetCustomerBankByCustomerBankId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBankDto))]
        public async Task<IActionResult> GetCustomerBank([FromQuery] long customerBankId)
        {
            return this.Ok(await _iCustomerService.GetCustomerBankByCustomerBankId(customerBankId));
        }

        [HttpGet("GetAllCustomerBank")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "GetAllCustomerBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBankDto))]
        public async Task<IActionResult> GetAllCustomerBank([FromQuery] long customerId)
        {
            return this.Ok(await _iCustomerService.GetAllCustomerBankByCustomerId(customerId));
        }

        [HttpGet("CreateCustomerBank")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "CreateCustomerBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBankDto))]
        public async Task<IActionResult> CreateCustomerBank()
        {
            return this.Ok(await _iCustomerService.CreateCustomerBank());
        }

        [HttpPost("SaveCustomerBank")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "SaveCustomerBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBankDto))]
        public async Task<IActionResult> SaveCustomerBank(CustomerBankDto request)
        {
            return this.Ok(await _iCustomerService.SaveCustomerBankAsync(request));
        }

        [HttpDelete("DeleteCustomerBank")]
        [SwaggerOperation(Tags = new[] { "Customer" }, Summary = "DeleteCustomerBank")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteCustomerBank([FromQuery] long customerBankId)
        {
            return this.Ok(await _iCustomerService.DeleteCustomerBankByCustomerId(customerBankId));
        }


        #endregion

        #region Vendor

        [HttpGet("GetVendorInitialData")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetVendorInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetVendorInitialData()
        {
            return this.Ok(await _iVendorService.GetVendorInitialDataAsync());
        }

        [HttpGet("GetVendorSearch")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetVendorSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorSearch))]
        public async Task<IActionResult> GetVendorSearch()
        {
            return this.Ok(await _iVendorService.GetVendorSearch());
        }

        [HttpPost("SearchVendor")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "SearchVendor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<VendorSearchResults>))]
        public async Task<IActionResult> SearchVendor(VendorSearch request)
        {
            return this.Ok(await _iVendorService.SearchVendor(request));
        }

        [HttpGet("GetVendor")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetVendor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorDto))]
        public async Task<IActionResult> GetVendor([FromQuery] long vendorId)
        {
            return this.Ok(await _iVendorService.GetVendorById(vendorId));
        }

        [HttpGet("CreateVendor")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "CreateVendor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorDto))]
        public async Task<IActionResult> CreateVendor()
        {
            return this.Ok(await _iVendorService.CreateVendor());
        }

        [HttpPost("SaveVendor")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "SaveVendor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorDto))]
        public async Task<IActionResult> SaveVendor(VendorDto request)
        {
            return this.Ok(await _iVendorService.SaveVendorAsync(request));
        }

        [HttpGet("GetVendorContact")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetVendorContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorContactDto))]
        public async Task<IActionResult> GetVendorContact([FromQuery] long vendorContactId)
        {
            return this.Ok(await _iVendorService.GetVendorContactById(vendorContactId));
        }

        [HttpGet("GetAllVendorContact")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetAllVendorContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBankDto))]
        public async Task<IActionResult> GetAllVendorContact([FromQuery] long vendorId)
        {
            return this.Ok(await _iVendorService.GetAllVendorContactByIdAsync(vendorId));
        }

        [HttpGet("CreateVendorContact")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "CreateVendorContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorContactDto))]
        public async Task<IActionResult> CreateVendorContact()
        {
            return this.Ok(await _iVendorService.CreateVendorContact());
        }

        [HttpPost("SaveVendorContact")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "SaveVendorContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorContactDto))]
        public async Task<IActionResult> SaveVendorContact(VendorContactDto request)
        {
            return this.Ok(await _iVendorService.SaveVendorContactAsync(request));
        }

        [HttpDelete("DeleteVendorContact")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "DeleteVendorContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteVendorContact([FromQuery] long vendorContactId)
        {
            return this.Ok(await _iVendorService.DeleteVendorContactAsync(vendorContactId));
        }

        [HttpGet("GetVendorBankDetail")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetVendorBankDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorBankDetailDto))]
        public async Task<IActionResult> GetVendorBankDetail([FromQuery] long vendorBankDetailId)
        {
            return this.Ok(await _iVendorService.GetVendorBankDetailById(vendorBankDetailId));
        }

        [HttpGet("GetAllVendorBankDetail")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "GetAllVendorBankDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorBankDetailSectionDto))]
        public async Task<IActionResult> GetAllVendorBankDetail([FromQuery] long vendorId)
        {
            return this.Ok(await _iVendorService.GetAllVendorBankDetailByIdAsync(vendorId));
        }

        [HttpGet("CreateVendorBankDetail")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "CreateVendorBankDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorBankDetailDto))]
        public async Task<IActionResult> CreateVendorBankDetail()
        {
            return this.Ok(await _iVendorService.CreateVendorBankDetail());
        }

        [HttpPost("SaveVendorBankDetail")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "SaveVendorBankDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VendorContactDto))]
        public async Task<IActionResult> SaveVendorBankDetail(VendorBankDetailDto request)
        {
            return this.Ok(await _iVendorService.SaveVendorBankDetailAsync(request));
        }

        [HttpDelete("DeleteVendorBankDetail")]
        [SwaggerOperation(Tags = new[] { "Vendor" }, Summary = "DeleteVendorBankDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteVendorBankDetail([FromQuery] long vendorBankDetailId)
        {
            return this.Ok(await _iVendorService.DeleteVendorBankDetailAsync(vendorBankDetailId));
        }


        #endregion
    }
}

