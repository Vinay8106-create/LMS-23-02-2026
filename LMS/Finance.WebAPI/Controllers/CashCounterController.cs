using Finance.Interfaces;
using Galaxy.Dto;
using LMS.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Finance.WebAPI.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]

    public class CashCounterController : ControllerBase
    {
        private readonly ICashCounterService _cashCounterService;
        public CashCounterController(ICashCounterService cashCounterService)
        {
            _cashCounterService = cashCounterService;
        }

        #region Cash Counter Initial Data 

        [HttpGet("CashCounterInitialData")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "cashCounterInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> CashCounterInitialData()
        {
            return this.Ok(await _cashCounterService.CashCounterInitialData());
        }

        #endregion

        #region Cash Counter Search

        [HttpGet("CreateCashCounterSearch")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "createCashCounterSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterSearch))]
        public async Task<IActionResult> CreateCashCounterSearch()
        {
            return this.Ok(await _cashCounterService.CreateCashCounterSearch());
        }

        [HttpPost("SearchCashCounter")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "searchCashCounter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CashCounterSearchResults>))]
        public async Task<IActionResult> SearchCashCounter([FromBody] CashCounterSearch request)
        {
            return this.Ok(await _cashCounterService.SearchCashCounter(request));
        }

        #endregion

        #region Create and Save Cash Counter

        [HttpGet("CreateCashCounter")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "createCashCounter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDto))]
        public async Task<IActionResult> CreateCashCounter()
        {
            return this.Ok(await _cashCounterService.CreateCashCounter());
        }

        [HttpPost("SaveCashCounter")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "saveCashCounter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDto))]
        public async Task<IActionResult> SaveCashCounter(CashCounterDto request)
        {
            return this.Ok(await _cashCounterService.SaveCashCounter(request));
        }

        #endregion

        #region Get Cash Countern By Id

        [HttpGet("GetCashCounternById")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "getCashCounterById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDto))]
        public async Task<IActionResult> GetCashCounterById(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.GetCashCounterById(cashCounterId));
        }

        #endregion

        #region Create and Save Cash Counter Notes

        [HttpGet("CreateCashCounterNotes")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "createCashCounterNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetail))]
        public async Task<IActionResult> CreateCashCounterNotes(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.CreateCashCounterNotes(cashCounterId));
        }

        [HttpPost("SaveCashCounterNotes")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "saveCashCounterNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetail))]
        public async Task<IActionResult> SaveCashCounterNotes(NotesDetail request)
        {
            return this.Ok(await _cashCounterService.SaveCashCounterNotes(request));
        }

        #endregion

        #region Load Cash Counter Notes

        [HttpGet("LoadCashCounterNotes")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadCashCounterNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetailSectionDto))]
        public async Task<IActionResult> LoadCashCounterNotes(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadCashCounterNotes(cashCounterId));
        }

        #endregion

        #region Screen Access, Self and Reassign

        [HttpGet("GetScreenAccess")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "getScreenAccess")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ScreenAccess))]
        public async Task<IActionResult> GetScreenAccess([FromQuery] long cashCounterId)
        {
            return this.Ok(await _cashCounterService.GetScreenAccess(cashCounterId));
        }

        [HttpPost("SelfAssign")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "selfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficer))]
        public async Task<IActionResult> SelfAssign(AssignedOfficer request)
        {
            return this.Ok(await _cashCounterService.SelfAssign(request));
        }

        [HttpPost("ReAssign")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "reAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficer))]
        public async Task<IActionResult> ReAssign(AssignedOfficer request)
        {
            return this.Ok(await _cashCounterService.ReAssign(request));
        }

        #endregion

        #region Assigned Officer DDL

        [HttpGet("CashCounterAssignedOfficersDDL")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "cashCounterAssignedOfficersDDL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> CashCounterAssignedOfficersDDL([FromQuery] string statusValue, string branchValue)
        {
            return this.Ok(await _cashCounterService.CashCounterAssignedOfficersDDL(statusValue, branchValue));
        }

        #endregion

        #region  Load Status and Email Histories

        [HttpGet("LoadCashCounterStatusHistories")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadCashCounterStatusHistories")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusHistorySectionDto))]
        public async Task<IActionResult> LoadCashCounterStatusHistories(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadCashCounterStatusHistories(cashCounterId));
        }

        [HttpGet("LoadCashCounterEmailHistories")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadCashCounterEmailHistories")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EmailHistorySectionDto))]
        public async Task<IActionResult> LoadCashCounterEmailHistories(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadCashCounterEmailHistories(cashCounterId));
        }

        #endregion

        #region Deposit Book Initial Data, Search Screen, Load Deposit Book

        [HttpGet("CashCounterDepositBookInitialData")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "cashCounterDepositBookInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> CashCounterDepositBookInitialData()
        {
            return this.Ok(await _cashCounterService.CashCounterDepositBookInitialData());
        }

        [HttpGet("CreateCashCounterDepositBookSearch")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "CreateCashCounterDepositBookSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDepositBookSearch))]
        public async Task<IActionResult> CreateCashCounterDepositBookSearch()
        {
            return this.Ok(await _cashCounterService.CreateCashCounterDepositBookSearch());
        }

        [HttpPost("SearchCashCounterDepositBook")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "searchCashCounterDepositBook")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CashCounterDepositBookSearchResults>))]
        public async Task<IActionResult> SearchCashCounterDepositBook(CashCounterDepositBookSearch request)
        {
            return this.Ok(await _cashCounterService.SearchCashCounterDepositBook(request));
        }

        [HttpGet("LoadDepositBooksByCashCounterId")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadDepositBooksByCashCounterId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDepositBookDto))]
        public async Task<IActionResult> LoadDepositBooksByCashCounterId(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadDepositBookByCashCounterId(cashCounterId));
        }

        #endregion

        #region Assigned Cashier and Assigned Officer

        [HttpGet("LoadAssignedCashiersByCashCounterId")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadAssignedCashiersByCashCounterId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterAssignedCashiers))]
        public async Task<IActionResult> LoadAssignedCashiersByCashCounterId(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadCashCounterAssignedCashierByCashCounterId(cashCounterId));
        }

        [HttpGet("LoadAssignedOfficerHistoryByCashCounterId")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "loadAssignedOfficerHistoryByCashCounterId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerSectionDto))]
        public async Task<IActionResult> LoadAssignedOfficerHistoryByCashCounterId(long cashCounterId)
        {
            return this.Ok(await _cashCounterService.LoadAssignedOfficerHistoryByCashCounterId(cashCounterId));
        }

        #endregion
        #region Operation Hour

        [HttpPost("SaveOperationHour")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "SaveOperationHour")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterOperationHourDto))]
        public async Task<IActionResult> SaveOperationHour(CashCounterOperationHourDto request)
        {
            return this.Ok(await _cashCounterService.SaveOperationHour(request));
        }

        [HttpPost("SaveOperationHours")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "SaveOperationHours")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounteroperatonHoursDto))]
        public async Task<IActionResult> SaveOperationHours(CashCounteroperatonHoursDto request)
        {
            return this.Ok(await _cashCounterService.SaveOperationHours(request));
        }

        [HttpGet("GetOperationHourByOperationHourId")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "GetOperationHourByOperationHourId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterOperationHourDto))]
        public async Task<IActionResult> GetOperationHourByOperationHourId(long operationHourId)
        {
            return this.Ok(await _cashCounterService.GetOperationHourByOperationHourId(operationHourId));
        }

        [HttpGet("GetAllOperationHoursByCashCounterId")]
        [SwaggerOperation(Tags = new[] { "CashCounter" }, Summary = "GetAllOperationHoursByCashCounterId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounteroperatonHoursDto))]
        public async Task<IActionResult> GetAllOperationHoursByCashCounterId(long CashCounterId)
        {
            return this.Ok(await _cashCounterService.GetAllOperationHoursBasedOnCashCounterId(CashCounterId));
        }

        #endregion
    }
}
