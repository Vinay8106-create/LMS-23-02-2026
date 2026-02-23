using Galaxy.Dto;
using LMS.Dto;
using LoanMasterModule.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LoanMaster.WebAPI.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]
    public class LoanMasterDraftController : ControllerBase
    {
        private readonly ILoanMasterDraftService _iLoanMasterDraftService;

        public LoanMasterDraftController(ILoanMasterDraftService iLoanMasterDraftService)
        {
            _iLoanMasterDraftService = iLoanMasterDraftService;
        }

        #region Initial data

        [HttpGet("GetLoanMasterDraftInitialData")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "GetLoanMasterDraftInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetLoanMasterDraftInitialData()
        {
            return this.Ok(await _iLoanMasterDraftService.GetLoanMasterDraftInitialData());
        }

        #endregion

        #region Search API

        [HttpGet("GetLoanMasterDraftSearch")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "getLoanMasterDraftSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftSearch))]
        public async Task<IActionResult> GetLoanMasterDraftSearch()
        {
            return this.Ok(await _iLoanMasterDraftService.GetLoanMasterDraftSearch());
        }

        [HttpPost("SearchLoanMasterDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SearchLoanMasterDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<LoanMasterDraftSearchResults>))]
        public async Task<IActionResult> SearchLoanMasterDraft(LoanMasterDraftSearch request)
        {
            return this.Ok(await _iLoanMasterDraftService.SearchLoanMasterDraft(request));
        }

        #endregion

        #region Loan Master Draft

        [HttpGet("CreateLoanMasterDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDto))]
        public async Task<IActionResult> CreateLoanMasterDraft()
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterDraft());
        }

        [HttpGet("GetLoanCodeByLoanType")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "GetLoanCodeByLoanType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(stringDto))]
        public async Task<IActionResult> GetLoanCodeByLoanType([FromQuery] string loanCode)
        {
            return this.Ok(await _iLoanMasterDraftService.GetLoanCodeByLoanType(loanCode));
        }

        [HttpPost("SaveLoanMasterDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDto))]
        public async Task<IActionResult> SaveLoanMasterDraft(LoanMasterDraftDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterDraft(request));
        }

        [HttpGet("OpenLoanMasterDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDto))]
        public async Task<IActionResult> OpenLoanMasterDraft([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterDraft(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft Detail

        [HttpGet("CreateLoanMasterDraftDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterDraftDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDetailDto))]
        public async Task<IActionResult> CreateLoanMasterDraftDetail()
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterDraftDetail());
        }

        [HttpPost("SaveLoanMasterDraftDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterDraftDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDetailDto))]
        public async Task<IActionResult> SaveLoanMasterDraftDetail(LoanMasterDraftDetailDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterDraftDetail(request));
        }

        [HttpGet("OpenLoanMasterDraftDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterDraftDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDetailDto))]
        public async Task<IActionResult> OpenLoanMasterDraftDetail([FromQuery] long loanMasterDraftDetailId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterDraftDetail(loanMasterDraftDetailId));
        }

        [HttpDelete("DeleteLoanMasterDraftDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "DeleteLoanMasterDraftDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanMasterDraftDetail(long loanMasterDraftDetailId)
        {
            await _iLoanMasterDraftService.DeleteLoanMasterDraftDetail(loanMasterDraftDetailId);
            return this.Ok();
        }

        [HttpGet("LoadLoanMasterDraftDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterDraftDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDraftDetailSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDraftDetail([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDraftDetail(loanMasterDraftId));
        }
        #endregion

        #region Loan Master Draft Fee

        [HttpGet("CreateLoanMasterFeeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterFeeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeDraftDto))]
        public async Task<IActionResult> CreateLoanMasterFeeDraft()
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterFeeDraft());
        }

        [HttpPost("SaveLoanMasterFeeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterFeeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeDraftDto))]
        public async Task<IActionResult> SaveLoanMasterFeeDraft(LoanMasterFeeDraftDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterFeeDraft(request));
        }

        [HttpGet("OpenLoanMasterFeeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterFeeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeDraftDto))]
        public async Task<IActionResult> OpenLoanMasterFeeDraft([FromQuery] long loanMasterFeeDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterFeeDraft(loanMasterFeeDraftId));
        }

        [HttpDelete("DeleteLoanMasterFeeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "DeleteLoanMasterFeeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanMasterFeeDraft(long loanMasterFeeDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.DeleteLoanMasterFeeDraft(loanMasterFeeDraftId));
        }

        [HttpGet("LoadLoanMasterFeeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterFeeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeDraftSectionDto))]
        public async Task<IActionResult> LoadLoanMasterFeeDraft([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterFeeDraft(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft Document

        [HttpGet("CreateLoanMasterDocumentDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterDocumentDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentDraftDto))]
        public async Task<IActionResult> CreateLoanMasterDocumentDraft([FromQuery] string request)
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterDocumentDraft(request));
        }

        [HttpPost("SaveLoanMasterDocumentDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterDocumentDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentDraftDto))]
        public async Task<IActionResult> SaveLoanMasterDocumentDraft(LoanMasterDocumentDraftDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterDocumentDraft(request));
        }

        [HttpGet("OpenLoanMasterDocumentDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterDocumentDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentDraftDto))]
        public async Task<IActionResult> OpenLoanMasterDocumentDraft([FromQuery] long loanMasterDocumentDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterDocumentDraft(loanMasterDocumentDraftId));
        }

        [HttpDelete("LoanMasterDocumentDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "DeleteLoanMasterDocumentDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanMasterDocumentDraft(long loanMasterDocumentDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.DeleteLoanMasterDocumentDraft(loanMasterDocumentDraftId));
        }

        [HttpGet("LoadLoanMasterDocumentDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterDocumentDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentDraftSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDocumentDraft([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDocumentDraft(loanMasterDraftId));
        }

        #endregion

        #region Loan Master AmountType Draft 

        [HttpGet("CreateLoanMasterAmountTypeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterAmountTypeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeDraftDto))]
        public async Task<IActionResult> CreateLoanMasterAmountTypeDraft()
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterAmountTypeDraft());
        }

        [HttpPost("SaveLoanMasterAmountTypeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterAmountTypeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeDraftDto))]
        public async Task<IActionResult> SaveLoanMasterAmountDraft(LoanMasterAmountTypeDraftDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterAmountTypeDraft(request));
        }

        [HttpGet("OpenLoanMasterAmountTypeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterAmountTypeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeDraftDto))]
        public async Task<IActionResult> OpenLoanMasterAmountDraft([FromQuery] long loanMasterAmountTypeDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterAmountTypeDraft(loanMasterAmountTypeDraftId));
        }

        [HttpDelete("DeleteLoanMasterAmountTypeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "DeleteLoanMasterAmountTypeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanMasterAmountDraft(long loanMasterAmountTypeDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.DeleteLoanMasterAmountTypeDraft(loanMasterAmountTypeDraftId));
        }

        [HttpGet("LoadLoanMasterAmountTypeDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterAmountTypeDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeDraftSectionDto))]
        public async Task<IActionResult> LoadLoanMasterAmountDraft([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterAmountTypeDraft(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft CheckList

        [HttpGet("CreateLoanMasterCheckListDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterCheckListDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListDraftDto))]
        public async Task<IActionResult> CreateLoanMasterCheckListDraft([FromQuery] string request)
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterCheckListDraft(request));
        }

        [HttpPost("SaveLoanMasterCheckListDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterCheckListDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListDraftDto))]
        public async Task<IActionResult> SaveLoanMasterCheckListDraft(LoanMasterCheckListDraftDto request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterCheckListDraft(request));
        }

        [HttpGet("OpenLoanMasterCheckListDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "OpenLoanMasterCheckListDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListDraftDto))]
        public async Task<IActionResult> OpenLoanMasterCheckListDraft([FromQuery] long loanMasterCheckListDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterCheckListDraft(loanMasterCheckListDraftId));
        }

        [HttpDelete("DeleteLoanMasterCheckListDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "DeleteLoanMasterCheckListDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanMasterCheckListDraft(long loanMasterCheckListDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.DeleteLoanMasterCheckListDraft(loanMasterCheckListDraftId));
        }

        [HttpGet("LoadLoanMasterCheckListDraft")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterCheckListDraft")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListDraftSectionDto))]
        public async Task<IActionResult> LoadLoanMasterCheckListDraft([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterCheckListDraft(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft Notes

        [HttpGet("CreateLoanMasterDraftNotes")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "CreateLoanMasterDraftNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetail))]
        public async Task<IActionResult> CreateLoanMasterDraftNotes([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.CreateLoanMasterDraftNotes(loanMasterDraftId));
        }

        [HttpPost("SaveLoanMasterDraftNotes")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SaveLoanMasterDraftNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetail))]
        public async Task<IActionResult> SaveLoanMasterDraftNotes(NotesDetail request)
        {
            return this.Ok(await _iLoanMasterDraftService.SaveLoanMasterDraftNotes(request));
        }

        [HttpGet("LoadLoanMasterDraftNotes")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterDraftNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(NotesDetailSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDraftNotes([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDraftNotes(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft Status History

        [HttpGet("LoadLoanMasterDraftStatusHistory")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterDraftStatusHistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusHistorySectionDto))]
        public async Task<IActionResult> LoadLoanMasterDraftStatusHistory([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDraftStatusHistory(loanMasterDraftId));
        }

        #endregion

        #region Loan Master Draft Assigned Officer

        [HttpGet("LoadLoanMasterDraftAssignedOfficer")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "LoadLoanMasterDraftAssignedOfficer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficerSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDraftAssignedOfficer([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDraftAssignedOfficer(loanMasterDraftId));
        }

        #endregion

        #region Screen Access , Self and Reassign

        [HttpGet("GetScreenAccess")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "GetScreenAccess")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ScreenAccess))]
        public async Task<IActionResult> GetScreenAccess([FromQuery] long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.GetScreenAccess(loanMasterDraftId));
        }

        [HttpPost("SelfAssign")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "SelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ScreenAccess))]
        public async Task<IActionResult> SelfAssign(AssignedOfficer request)
        {
            return this.Ok(await _iLoanMasterDraftService.SelfAssign(request));
        }

        [HttpPost("ReAssign")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "ReAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AssignedOfficer))]
        public async Task<IActionResult> ReAssign(AssignedOfficer request)
        {
            return this.Ok(await _iLoanMasterDraftService.ReAssign(request));
        }

        [HttpGet("GetAllLoanMasterDraftOfficersDDL")]
        [SwaggerOperation(Tags = new[] { "LoanMasterDraft" }, Summary = "GetAllLoanMasterDraftOfficersDDL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetAllLoanMasterDraftAssignedOfficers([FromQuery] string statusValue, long loanMasterDraftId)
        {
            return this.Ok(await _iLoanMasterDraftService.GetAllLoanMasterDraftAssignedOfficer(statusValue, loanMasterDraftId));
        }

        #endregion

        #region Loan Master

        [HttpGet("GetLoanMasterSearch")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "getLoanMasterSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterSearch))]
        public async Task<IActionResult> GetLoanMasterSearch()
        {
            return this.Ok(await _iLoanMasterDraftService.GetLoanMasterSearch());
        }

        [HttpPost("SearchLoanMaster")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "SearchLoanMaster")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<LoanMasterSearchResults>))]
        public async Task<IActionResult> SearchLoanMaster(LoanMasterSearch request)
        {
            return this.Ok(await _iLoanMasterDraftService.SearchLoanMaster(request));
        }

        [HttpGet("OpenLoanMaster")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMaster")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDto))]
        public async Task<IActionResult> OpenLoanMaster([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMaster(loanMasterId));
        }

        #endregion

        #region Loan Master Detail

        [HttpGet("OpenLoanMasterDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMasterDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDetailDto))]
        public async Task<IActionResult> OpenLoanMasterDetail([FromQuery] long loanMasterDetailId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterDetail(loanMasterDetailId));
        }

        [HttpGet("LoadLoanMasterDetail")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "LoadLoanMasterDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDetailSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDetail([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDetail(loanMasterId));
        }

        #endregion

        #region Loan Master Fee

        [HttpGet("OpenLoanMasterFee")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMasterFee")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeDto))]
        public async Task<IActionResult> OpenLoanMasterFee([FromQuery] long loanMasterFeeId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterFee(loanMasterFeeId));
        }

        [HttpGet("LoadLoanMasterFee")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "LoadLoanMasterFee")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterFeeSectionDto))]
        public async Task<IActionResult> LoadLoanMasterFee([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterFee(loanMasterId));
        }

        #endregion

        #region Loan Master Document

        [HttpGet("OpenLoanMasterDocument")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMasterDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentDto))]
        public async Task<IActionResult> OpenLoanMasterDocument([FromQuery] long loanMasterDocumentId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterDocument(loanMasterDocumentId));
        }

        [HttpGet("LoadLoanMasterDocument")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "LoadLoanMasterDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterDocumentSectionDto))]
        public async Task<IActionResult> LoadLoanMasterDocument([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterDocument(loanMasterId));
        }

        #endregion

        #region Laon Master Amount Type

        [HttpGet("OpenLoanMasterAmountType")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMasterAmountType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeDto))]
        public async Task<IActionResult> OpenLoanMasterAmountType([FromQuery] long loanMasterAmountTypeId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterAmountType(loanMasterAmountTypeId));
        }

        [HttpGet("LoadLoanMasterAmountType")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "LoadLoanMasterAmountType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterAmountTypeSectionDto))]
        public async Task<IActionResult> LoadLoanMasterAmountType([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterAmountType(loanMasterId));
        }

        #endregion

        #region Loan Master CheckList

        [HttpGet("OpenLoanMasterCheckList")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "OpenLoanMasterCheckList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListDto))]
        public async Task<IActionResult> OpenLoanMasterCheckList([FromQuery] long loanMasterCheckListId)
        {
            return this.Ok(await _iLoanMasterDraftService.OpenLoanMasterCheckList(loanMasterCheckListId));
        }

        [HttpGet("LoadLoanMasterCheckList")]
        [SwaggerOperation(Tags = new[] { "LoanMaster" }, Summary = "LoadLoanMasterCheckList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMasterCheckListSectionDto))]
        public async Task<IActionResult> LoadLoanMasterCheckList([FromQuery] long loanMasterId)
        {
            return this.Ok(await _iLoanMasterDraftService.LoadLoanMasterCheckList(loanMasterId));
        }

        #endregion
    }
}
