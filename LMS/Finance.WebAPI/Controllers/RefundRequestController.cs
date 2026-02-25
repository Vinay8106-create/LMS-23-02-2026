using Finance.Interfaces;
using Galaxy.Dto;
using LMS.Dto;
using LMS.Utility;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Finance.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefundRequestController : ControllerBase
    {
        protected readonly IRefundRequestSearchService _refundRequestSearchService;
        protected readonly IRefundRequestService _refundRequestService;
        public RefundRequestController(IRefundRequestSearchService refundRequestSearchService, IRefundRequestService refundRequestService)
        {
            _refundRequestSearchService = refundRequestSearchService;
            _refundRequestService = refundRequestService;
        }

        #region RefundRequest Search
        [HttpGet("RefundRequestSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "GetRefundRequestSearchInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetRefundRequestSearchInitialData()
        {
            var response = await _refundRequestSearchService.GetRefundRequestSearchInitialData();
            return this.ok(response);
        }

        [HttpGet("RefundRequestSearch")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "GetRefundRequestSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RefundRequestSearchDto))]
        public async Task<IActionResult> GetRefundRequestSearch()
        {
            var response = await _refundRequestSearchService.GetRefundRequestSearch();
            return this.ok(response);
        }

        [HttpPost("SearchRefundRequest")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "SearchRefundRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<RefundRequestSearchResultDto>))]
        public async Task<IActionResult> SearchRefundRequest(RefundRequestSearchDto refundRequestSearchDto)
        {
            var response = await _refundRequestSearchService.SearchRefundRequest(refundRequestSearchDto);
            return this.ok(response);
        }

        [HttpPost("GenarateRefundRequestSearchResultsAsExcel")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "GenarateRefundRequestSearchResultsAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ByteResponse))]
        public async Task<IActionResult> GenarateRefundRequestSearchResultsAsExcel(RefundRequestSearchDto refundRequestSearch)
        {
            var byteResponse = await _refundRequestSearchService.GenarateRefundRequestSearchResultsAsExcel(refundRequestSearch);
            if (byteResponse is null)
                return BadRequest("ByteResponse is null.");

            if ((byteResponse.Msg?.ErrorMessage == null || byteResponse.Msg.ErrorMessage.Count == 0)
                && byteResponse.ByteData?.Length > 0
                && !string.IsNullOrWhiteSpace(byteResponse.FileName)
                && !string.IsNullOrWhiteSpace(byteResponse.ContentType))
            {
                Response.Headers.Append("Content-Disposition", $"attachment; filename={byteResponse.FileName}");
                Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
                return File(byteResponse.ByteData, byteResponse.ContentType, byteResponse.FileName);
            }
            return Ok(byteResponse);
        }
        #endregion

        #region Refund Request
        [HttpGet("RefundRequestInitialData")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "GetRefundRequestInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetRefundRequestInitialData()
        {
            var response = await _refundRequestService.GetRefundRequestInitialData();
            return this.ok(response);
        }

        [HttpGet("CreateRefundRequest")]
        [SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "CreateRefundRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RefundRequestDto))]
        public async Task<IActionResult> CreateRefundRequest()
        {
            var response = await _refundRequestService.CreateRefundRequest();
            return this.ok(response);
        }

        //[HttpPost("SaveRefundRequest")]
        //[SwaggerOperation(Tags = new[] { "RefundRequest" }, Summary = "SaveRefundRequest")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RefundRequestDto))]
        //public async Task<IActionResult> SaveRefundRequest(RefundRequestDto refundRequestDto)
        //{
        //    var response = await _refundRequestService.SaveRefundRequest(refundRequestDto);
        //    return this.ok(response);
        //}
        #endregion
    }
}
