using Finance.Interfaces;
using Galaxy.Dto;
using ITGAcc.Integration.Application;
using LMS.Dto;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Finance.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status501NotImplemented, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status408RequestTimeout, Type = typeof(AppMessage))]
    public class ReceiptController : ControllerBase
    {

        private readonly IReceiptService _receiptService;
        protected readonly IAccBaseCompanyService _accBaseCompanyService;

        public ReceiptController(IReceiptService receiptService, IAccBaseCompanyService accBaseCompanyService)
        {
            _receiptService = receiptService;
            _accBaseCompanyService = accBaseCompanyService;
        }


        [HttpGet("GetSearchReceiptInitialData")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getSearchReceiptInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetSearchReceiptInitialData() => Ok(await _receiptService.GetSearchReceiptInitialDataAsync());

        #region CreateReceipt
        [HttpGet("CreateDepositBookReceipt")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "createDepositBookReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReceiptDto))]
        public async Task<IActionResult> CreateDepositBookReceipt([FromQuery] long cashcounterId, long depositBookId, long cashierId)
        {
            var response = await _receiptService.CreateReceiptAsync(cashcounterId, depositBookId, cashierId);
            return this.Ok(response);
        }

        [HttpPost("SaveReceipt")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "saveReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReceiptDto))]
        public async Task<IActionResult> SaveReceipt(ReceiptDto request) => Ok(await _receiptService.SaveReceiptAsync(request));
        #endregion

        #region Load Loan Applications By Customer Id
        [HttpGet("LoadLoanApplicationsByCustomerId")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "LoadLoanApplicationsByCustomerId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReceiptDto))]
        public async Task<IActionResult> LoadLoanApplicationsByCustomerId(long CustomerId)
        {
            var response = await _receiptService.LoadLoanApplicationByCustomerId(CustomerId);
            return this.Ok(response);
        }
        #endregion


        #region GetReceiptById

        [HttpGet("GetReceiptById")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getReceiptById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReceiptDto))]
        public async Task<IActionResult> GetReceiptById([FromQuery] long receiptId) => Ok(await _receiptService.GetReceiptByIdAsync(receiptId));

        #endregion

        #region Get Remittance Allocation
        [HttpGet("GetRemittanceAllocations")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getRemittanceAllocations")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RemittanceAllocations))]
        public async Task<IActionResult> GetRemittanceAllocations([FromQuery] long receiptId) => Ok(await _receiptService.GetRemittanceAllocationsAsync(receiptId));
        #endregion

        #region GetRemittanceInitialData
        [HttpGet("GetRemittanceInitialData")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getRemittanceInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetRemittanceInitialData() => Ok(await _receiptService.GetRemittanceInitialDataAsync());
        #endregion

        [HttpGet("GetRemittancesByReceiptId")]     // this method have Policy and Stored Procedure, Build it later
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getRemittancesByReceiptId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Remittances))]
        public async Task<IActionResult> GetRemittancesByReceiptId([FromQuery] long receiptId) => Ok(await _receiptService.GetRemittancesByIdAsync(receiptId));

        [HttpGet("GetReceiptDetailInitialData")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getReceiptDetailInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetReceiptDetailInitialData() => Ok(await _receiptService.GetReceiptDetailInitialDataAsync());


        [HttpGet("GetReceiptDetailsByReceiptId")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "getReceiptDetailsByReceiptId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReceiptDetails))]
        public async Task<IActionResult> GetReceiptDetailsByReceiptId([FromQuery] long receiptId) => Ok(await _receiptService.GetReceiptDetailsByReceiptIdAsync(receiptId));

        [HttpGet("ViewReceiptAsync")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "viewReceiptAsync")]
        public async Task<IActionResult> ViewReceiptAsync([FromQuery] long receiptId, string clientTimeZone) => File((await _receiptService.
        ViewReceiptAsync(receiptId, clientTimeZone)).ByteData, "application/pdf", "receipt.pdf");

        #region Remittance
        [HttpGet("Remittance")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "createRemittanceAsync")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RemittanceDto))]
        public async Task<IActionResult> CreateRemittance([FromQuery] long receiptId) => Ok(await _receiptService.CreateRemittanceAsync(receiptId));

        [HttpPost("Remittance")]
        [SwaggerOperation(Tags = new[] { "Receipt" }, Summary = "saveRemittance")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RemittanceDto))]
        public async Task<IActionResult> SaveRemittance([FromBody] RemittanceDto request) => Ok(await _receiptService.SaveRemittanceAsync(request));
        // change the status code to 201 after break
        #endregion
    }
}