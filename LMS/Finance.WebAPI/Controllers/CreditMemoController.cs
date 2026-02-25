using Finance.Interfaces;
using Galaxy.Dto;
using LMS.Dto;
using LMS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Finance.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status501NotImplemented, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status408RequestTimeout, Type = typeof(AppMessage))]
    public class CreditMemoController : ControllerBase
    {
        private readonly ICreditMemoCommandService _creditMemoApplicationService;
        private readonly ICreditMemoWorkFlowService _creditMemoWorkFlowService;
        private readonly ICreditMemoQueryService _creditMemoQueryService;
        private readonly ICreditMemoReportingService _creditMemoReportingService;

        public CreditMemoController(ICreditMemoCommandService creditMemoApplicationService,
            ICreditMemoWorkFlowService creditMemoWorkFlowService, ICreditMemoQueryService creditMemoQueryService,
            ICreditMemoReportingService creditMemoReportingService)
        {
            _creditMemoApplicationService = creditMemoApplicationService;
            _creditMemoWorkFlowService = creditMemoWorkFlowService;
            _creditMemoQueryService = creditMemoQueryService;
            _creditMemoReportingService = creditMemoReportingService;
        }

        [HttpPost("DownloadCreditMemoResultsAsExcel")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "DownloadCreditMemoResultsAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        public async Task<IActionResult> DownloadCreditMemoResultsAsExcel(CreditMemoSearchDto CreditMemoSearch)
        {
            return this.GetFileResponse(await _creditMemoReportingService.DownloadCreditMemoResultsAsExcel(CreditMemoSearch));
        }

        #region CreditMemo Search
        [HttpGet("CreditMemoSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCreditMemoSearchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetCreditMemoSearchInitialData()
        {
            return this.Ok(await _creditMemoQueryService.GetCreditMemoSearchInitialData());
        }

        [HttpGet("CreateCreditMemoSearch")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "CreateCreditMemoSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoSearchDto))]
        public IActionResult CreateCreditMemoSearch()
        {
            return this.Ok(new CreditMemoSearchDto());
        }

        [HttpPost("SearchCreditMemo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "SearchCreditMemo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CreditMemoSearchResultsDto>))]
        public async Task<IActionResult> SearchCreditMemo(CreditMemoSearchDto CreditMemoSearch)
        {
            return this.Ok(await _creditMemoApplicationService.SearchCreditMemosAsync(CreditMemoSearch));
        }
        #endregion


        #region CreditMemo
        [HttpGet("CreateNewCreditMemo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "CreateNewCreditMemo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoHeaderInformationDto))]
        public async Task<IActionResult> CreateNewCreditMemo()
        {
            return this.Ok(await _creditMemoApplicationService.CreateCreditMemo());
        }

        [HttpPost("SaveCreditMemo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "SaveCreditMemo")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CreditMemoHeaderInformationDto))]
        public async Task<IActionResult> SaveCreditMemo(CreditMemoHeaderInformationDto CreditMemoHeaderInformationDto)
        {
            return this.Ok(await _creditMemoApplicationService.SaveCreditMemo(CreditMemoHeaderInformationDto));
        }

        [HttpGet("GetCreditMemoById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCreditMemoById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoHeaderInformationDto))]
        public async Task<IActionResult> GetCreditMemoById([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoApplicationService.GetCreditMemoById(CreditMemoId));
        }

        [HttpDelete("CreditMemoById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "DeleteCreditMemoById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteCreditMemoById(long CreditMemoId)
        {
            await _creditMemoApplicationService.DeleteCreditMemoById(CreditMemoId);
            return Ok(new SuccessResponse()
            {
                Msg = new AppMessage
                {
                    InfoMessage = new uMessageDto
                    {
                        Id = (int)CreditMemoId,
                        Msg = "Deleted successfully",
                    }
                },
                IsDeleted = true
            });
        }

        [HttpGet("GetCustomerInformationForCreditMemoByCustomerRefNo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCustomerInformationForCreditMemoByCustomerRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoHeaderInformationDto))]
        public async Task<IActionResult> GetCustomerInformationForCreditMemoByCustomerRefNo([FromQuery] string CustomerRefNo)
        {
            return this.Ok(await _creditMemoQueryService.GetCustomerInformationForCreditMemoByCustomerRefNo(CustomerRefNo));
        }

        [HttpGet("GetAllRemittanceByCustomerRefNo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllRemittanceByCustomerRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<RemittanceCreditMemo>))]
        public async Task<IActionResult> GetAllRemittanceByCustomerRefNo([FromQuery] string CustomerRefNo, long CustomerId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllRemittanceByCustomerRefNo(CustomerRefNo, CustomerId));
        }

        [HttpPost("SelfAssignCreditMemo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "SelfAssignCreditMemo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerDetails))]
        public async Task<IActionResult> SelfAssignCreditMemo(AssignedOfficerDetails AssignedOfficerDetails)
        {
            return this.Ok(await _creditMemoWorkFlowService.SelfAssignCreditMemo(AssignedOfficerDetails));
        }

        [HttpPost("ReAssignCreditMemo")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "ReAssignCreditMemo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerDetails))]
        public async Task<IActionResult> ReAssignCreditMemo(AssignedOfficerDetails AssignedOfficerDetails)
        {
            return this.Ok(await _creditMemoWorkFlowService.ReAssignCreditMemo(AssignedOfficerDetails));
        }

        [HttpGet("GetCreditMemoAssignedOfficerBranchInitialData")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCreditMemoAssignedOfficerBranchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCreditMemoAssignedOfficerBranchInitialData()
        {
            return this.Ok(await _creditMemoQueryService.GetCreditMemoAssignedOfficerBranchInitialData());
        }

        [HttpGet("GetCreditMemoAssignedOfficerInitialData")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCreditMemoAssignedOfficerInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDL))]
        public async Task<IActionResult> GetCreditMemoAssignedOfficerInitialData([FromQuery] string Branch, string Status)
        {
            return this.Ok(await _creditMemoQueryService.GetCreditMemoAssignedOfficerInitialData(Branch, Status));
        }

        [HttpGet("GetCreditMemoStatusDDL")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetCreditMemoStatusDDL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDL))]
        public async Task<IActionResult> GetCreditMemoStatusDDL([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetCreditMemoStatusDDL(CreditMemoId));
        }
        #endregion

        #region CreditMemo Assigned Officer
        [HttpGet("GetAllCreditMemoAssignedOfficerHistoryById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllCreditMemoAssignedOfficerHistoryById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerSection))]
        public async Task<IActionResult> GetAllCreditMemoAssignedOfficerHistoryById([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoWorkFlowService.GetAllCreditMemoAssignedOfficerHistoryById(CreditMemoId));
        }



        [HttpGet("CreateCreditMemoAssignedOfficer")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "CreateCreditMemoAssignedOfficer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerDetails))]
        public async Task<IActionResult> CreateCreditMemoAssignedOfficer([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.CreateCreditMemoAssignedOfficer(CreditMemoId));
        }

        #endregion

        #region CreditMemo Notes
        [HttpGet("CreditMemoNotes")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "CreateCreditMemoNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NoteDetails))]
        public async Task<IActionResult> CreateCreditMemoNotes([FromQuery] long creditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.CreateCreditMemoNotes(creditMemoId));
        }

        [HttpPost("CreditMemoNotes")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "SaveCreditMemoNotes")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(NoteDetails))]
        public async Task<IActionResult> SaveCreditMemoNotes(NoteDetails noteDetails)
        {
            var result = await _creditMemoApplicationService.SaveCreditMemoNotes(noteDetails);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("GetAllCreditMemoNotesById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllCreditMemoNotesById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesSection))]
        public async Task<IActionResult> GetAllCreditMemoNotesById([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllCreditMemoNotesById(CreditMemoId));
        }


        #endregion

        #region Credit Memo Status History
        [HttpGet("GetAllCreditMemoStatusHistoryById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllCreditMemoStatusHistoryById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusHistorySection))]
        public async Task<IActionResult> GetAllCreditMemoStatusHistoryById([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllCreditMemoStatusHistoryById(CreditMemoId));
        }
        #endregion

        #region Credit Memo mail History
        [HttpGet("GetAllCreditMemoEmailHistoryById")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllCreditMemoEmailHistoryById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EmailHistorySection))]
        public async Task<IActionResult> GetAllCreditMemoEmailHistoryById([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllCreditMemoEmailHistoryById(CreditMemoId));
        }
        #endregion

        #region Credit Memo Refund Request
        [HttpGet("GetAllRefundRequestByCreditMemoId")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllRefundRequestByCreditMemoId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoRefundRequestsDto))]
        public async Task<IActionResult> GetAllRefundRequestByCreditMemoId([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllRefundRequestByCreditMemoId(CreditMemoId));
        }
        #endregion

        #region CreditMemoRecipt
        [HttpGet("GetAllReciptByCreditMemoId")]
        [SwaggerOperation(Tags = new[] { "CreditMemo" }, Summary = "GetAllReciptByCreditMemoId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditMemoReceiptsDto))]
        public async Task<IActionResult> GetAllReciptByCreditMemoId([FromQuery] long CreditMemoId)
        {
            return this.Ok(await _creditMemoQueryService.GetAllReciptByCreditMemoId(CreditMemoId));
        }
        #endregion
    }
}
