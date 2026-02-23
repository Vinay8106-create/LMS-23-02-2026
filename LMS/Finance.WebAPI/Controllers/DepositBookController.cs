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
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]
    public class DepositBookController : ControllerBase
    {
        private readonly IDepositBookService _DepositBookService;
        public DepositBookController(IDepositBookService DepositBookService)
        {
            _DepositBookService = DepositBookService;
        }

        #region Deposit Book Search InitialData

        [HttpGet("GetDepositBookSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetDepositBookSearchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDepositBookSearchInitialData()
        {
            var response = await _DepositBookService.GetDepositBookSearchInitialData();
            return this.Ok(response);
        }

        [HttpGet("GetDepositBookSearch")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetDepositBookSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookSearchDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDepositBookSearch()
        {
            var response = await _DepositBookService.GetDepositBookSearch();
            return this.Ok(response);
        }

        [HttpPost("DepositBookSearch")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "DepositBookSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<DepositBookSearchResultDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SearchDepositBook(DepositBookSearchDto depositBookSearch)
        {
            var response = await _DepositBookService.SearchDepositBook(depositBookSearch);
            return this.Ok(response);
        }

        [HttpPost("GenerateDepositBookSearchResultAsExcel")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GenerateDepositBookSearchResultAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GenerateDepositBookSearchResultAsExcel(DepositBookSearchDto depositBookSearch)
        {
            var response = await _DepositBookService.GenerateDepositBookSearchResultAsExcel(depositBookSearch);
            return this.GetFileResponse(response);
        }

        #endregion

        #region Deposit Book

        [HttpGet("GetDepositBookInitialData")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetDepositBookInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDepositBookInitialData()
        {
            var response = await _DepositBookService.GetDepositBookInitialData();
            return this.Ok(response);
        }

        [HttpGet("CreateDepositBook")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "CreateDepositBook")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> CreateDepositBook()
        {
            var response = await _DepositBookService.CreateDepositBook();
            return this.Ok(response);
        }

        [HttpGet("GetAllCashCounterByBranchValue")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetAllCashCounterByBranchValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetAllCashCounterByBranchValue(string BranchValue)
        {
            var response = await _DepositBookService.GetAllCashCounterByBranchValue(BranchValue);
            return this.Ok(response);
        }

        [HttpPost("SaveDepositBook")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "SaveDepositBook")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> SaveDepositBook(DepositBookDto depositBookDto)
        {
            var response = await _DepositBookService.SaveDepositBook(depositBookDto);
            return this.Ok(response);
        }

        [HttpGet("GetDepositBookByDepositBookId")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetDepositBookByDepositBookId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDepositBookByDepositBookId(long DepositBookId)
        {
            var response = await _DepositBookService.GetDepositBookByDepositBookId(DepositBookId);
            return this.Ok(response);
        }
        #endregion

        #region Deposit Book StatusHistory
        //[HttpGet("GetAllReceiptsByDepositBookId")]
        //[SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetAllReceiptsByDepositBookId")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookReceiptDetails))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        //public async Task<IActionResult> GetAllReceiptsByDepositBookId(long DepositBookId)
        //{
        //    var response = await _DepositBookService.GetAllReceiptsByDepositBookId(DepositBookId);
        //    return this.Ok(response);
        //}

        //[HttpGet("GetAllDepositBookStatusHistoryByDepositBookId")]
        //[SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetAllDepositBookStatusHistoryByDepositBookId")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusHistorySection))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        //public async Task<IActionResult> GetAllDepositBookStatusHistoryByDepositBookId(long DepositBookId)
        //{
        //    var response = await _DepositBookService.GetAllDepositBookStatusHistoryByDepositBookId(DepositBookId);
        //    return this.Ok(response);
        //}
        #endregion

        //#region Deposit Book Summary
        //[HttpGet("GenerateDepositBookSummaryByDepositBookId")]
        //[SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GenerateDepositBookSummaryByDepositBookId")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookSummaries))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        //public async Task<IActionResult> GenerateDepositBookSummaryByDepositBookId(long DepositBookId)
        //{
        //    var response = await _DepositBookService.GenerateDepositBookSummaryByDepositBookId(DepositBookId);
        //    return this.Ok(response);
        //}
        //#endregion


        #region Deposit Book Receipt Search

        #region GetDepositBookReceiptSearchInitialData
        [HttpGet("GetDepositBookReceiptSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "GetDepositBookReceiptSearchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> GetDepositBookReceiptSearchInitialData()
        {
            var response = await _DepositBookService.GetDepositBookReceiptSearchInitialData();
            return this.Ok(response);
        }
        #endregion

        #region CreateDepositBookReceiptSearch
        [HttpGet("CreateDepositBookReceiptSearch")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "CreateDepositBookReceiptSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepositBookReceiptSearchDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> CreateDepositBookReceiptSearch()
        {
            var response = await _DepositBookService.CreateDepositBookReceiptSearch();
            return this.Ok(response);
        }
        #endregion

        #region DepositBookReceiptSearch
        [HttpPost("DepositBookReceiptSearch")]
        [SwaggerOperation(Tags = new[] { "DepositBook" }, Summary = "DepositBookReceiptSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<DepositBookReceiptSearchResultDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
        public async Task<IActionResult> DepositBookReceiptSearch(DepositBookReceiptSearchDto depositBookSearchDto)
        {
            var response = await _DepositBookService.DepositBookReceiptSearch(depositBookSearchDto);
            return this.Ok(response);
        }
        #endregion
        #endregion
    }
}
