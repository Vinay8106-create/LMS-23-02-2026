using Finance.Interfaces;
using Galaxy.Dto;
using LMS.Dto;
using LMS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Finance.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class AssignedCashierController : ControllerBase
    {
        private readonly IAssignedCashierService _AssignedCashierService;

        public AssignedCashierController(IAssignedCashierService AssignedCashierService)
        {
            _AssignedCashierService = AssignedCashierService;
        }

        #region Search

        #region GetCashierSearchInitialData
        [HttpGet("GetAssignedCashierSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierSearchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierSearchInitialData()
        {
            var response = await _AssignedCashierService.GetCashierSearchInitialData();
            return this.ok(response);
        }

        [HttpGet("GetAssignedCashierSearch")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashierSearchDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierSearch()
        {
            var response = await _AssignedCashierService.GetCashierSearch();
            return this.ok(response);
        }

        [HttpPost("SearchAssignedCashier")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "SearchAssignedCashier")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CashierSearchResultsDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SearchCashier(CashierSearchDto request)
        {
            var response = await _AssignedCashierService.SearchCashier(request);
            return this.ok(response);
        }

        [HttpPost("GenerateAssignedCashierSearchResultAsCSV")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GenerateAssignedCashierSearchResultAsCSV")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GenerateCashierSearchResultAsCSV(CashierSearchDto request)
        {
            var response = await _AssignedCashierService.GenerateCashierSearchResultAsCSV(request);
            return this.GetFileResponse(response);
        }

        [HttpPost("GenerateAssignedCashierSearchResultAsPDF")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GenerateAssignedCashierSearchResultAsPDF")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GenerateCashierSearchResultAsPDF(CashierSearchDto request)
        {
            var response = await _AssignedCashierService.GenerateCashierSearchResultAsPDF(request);
            return this.GetFileResponse(response);
        }
        #endregion

        #endregion

        #region Assigned Cashier Details

        [HttpPost("GetAssignedCashierInitialData")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CashierSearchResultsDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierInitialData()
        {
            var response = await _AssignedCashierService.GetCashierInitialData();
            return this.Ok(response);
        }

        [HttpGet("GetAllAssignedCashiersByCashCounterBranch")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAllAssignedCashiersByCashCounterBranch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<CashierSearchResultsDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetAllCashiersByCashCounterBranch(string branch)
        {
            var response = await _AssignedCashierService.GetAllCashiersByCashCounterBranch(branch);
            return this.ok(response);
        }

        [HttpGet("CreateAssignedCashierForCashCounter")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "CreateAssignedCashierForCashCounter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterCashierDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> CreateCashierForCashCounter()
        {
            var response = await _AssignedCashierService.CreateCashierForCashCounter();
            return this.ok(response);
        }

        [HttpPost("SaveAssignedCashierForCashCounter")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "SaveAssignedCashierForCashCounter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterCashierDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SaveCashierForCashCounter(CashCounterCashierDto request)
        {
            var response = await _AssignedCashierService.SaveCashierForCashCounter(request);
            return this.ok(response);
        }

        [HttpGet("GetAssignedCashierByCashierId")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierByCashierId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterCashierDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierByCashierId(long AssignedCashierId)
        {
            var response = await _AssignedCashierService.GetCashierByCashierId(AssignedCashierId);
            return this.ok(response);
        }

        [HttpGet("GetAssignedCashierHeaderInformationByAssignedCashierId")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierHeaderInformationByAssignedCashierId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterHeaderDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierHeaderInformationByAssignedCashierId([FromQuery] long AssignedCashierId)
        {
            var response = await _AssignedCashierService.GetCashierHeaderInformationByAssignedCashierId(AssignedCashierId);
            return this.ok(response);
        }
        #endregion


        #region GetList
        [HttpGet("GetAllAssignedCashiersByCashCounterId")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAllAssignedCashiersByCashCounterId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterCashiers))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetAllCashiersByCashCounterId(long CashCounterId)
        {
            var response = await _AssignedCashierService.GetAllCashiersByCashCounterId(CashCounterId);
            return this.ok(response);
        }

        [HttpGet("GetAssignedCashierHistoryByCashierId")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAssignedCashierHistoryByCashierId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterCashierHistorySectionDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetCashierHistoryByCashierId(long AssignedCashierId)
        {
            var response = await _AssignedCashierService.GetCashierHistoryByCashierId(AssignedCashierId);
            return this.ok(response);
        }

        [HttpGet("GetAllDepositBookByAssignedCashierId")]
        [SwaggerOperation(Tags = new[] { "AssignedCashier" }, Summary = "GetAllDepositBookByAssignedCashierId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CashCounterDepositBookDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetAllDepositBookByCashierId(long AssignedCashierId, long CashCounterId)
        {
            var response = await _AssignedCashierService.GetAllDepositBookByCashierId(AssignedCashierId, CashCounterId);
            return this.ok(response);
        }


        #endregion
    }
}