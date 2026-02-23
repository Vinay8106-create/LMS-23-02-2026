using Galaxy.Dto;
using LMS.Dto;
using LMS.Dto.LoanApplications.Model.LoanApplicant;
using LMS.Dto.LoanApplications.Model.LoanApplication;
using LoanMasterModule.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LoanMaster.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(AppMessage))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(AppMessage))]
    public class LoanApplicationController : ControllerBase
    {
        private readonly ILoanApplicationsService _loanApplicationsService;
        public LoanApplicationController(ILoanApplicationsService loanApplicationsService)
        {
            _loanApplicationsService = loanApplicationsService;
        }

        #region Loan Eligibility Customer

        [HttpGet("CreateLoanEligibilityCustomer")]
        [SwaggerOperation(Tags = new[] { "LoanEligibility" }, Summary = "CreateLoanEligibilityCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEligibilityDto))]
        public async Task<IActionResult> CreateLoanEligibilityCustomer()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanEligibility());
        }

        [HttpPost("SaveLoanEligibilityCustomer")]
        [SwaggerOperation(Tags = new[] { "LoanEligibility" }, Summary = "SaveLoanEligibilityCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEligibilityDto))]
        public async Task<IActionResult> SaveLoanEligibilityCustomer(LoanEligibilityDto loanEligibilityDto)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanEligibility(loanEligibilityDto));
        }

        [HttpGet("OpenLoanEligibilityCustomer")]
        [SwaggerOperation(Tags = new[] { "LoanEligibility" }, Summary = "OpenLoanEligibilityCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEligibilityDto))]
        public async Task<IActionResult> OpenLoanEligibilityCustomer(long loanEligibilityCustomerId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanEligibility(loanEligibilityCustomerId));
        }

        [HttpGet("GetLoanEligibilityDetails")]
        [SwaggerOperation(Tags = new[] { "LoanEligibility" }, Summary = "GetLoanEligibilityDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEligibilityDetailDto))]
        public async Task<IActionResult> GetLoanEligibilityDetails([FromQuery] string request)
        {
            return this.Ok(await _loanApplicationsService.GetLoanEligibilityDetails(request));
        }
        #endregion

        #region GetInitialData For Loan Application

        [HttpGet("GetLoanApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "GetLoanApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetLoanApplicationInitialData()
        {
            return this.Ok(await _loanApplicationsService.GetLoanApplicationInitialData());
        }

        [HttpGet("GetLoanApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "GetLoanApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationSearch))]
        public async Task<IActionResult> GetLoanApplicationSearch()
        {
            return this.Ok(await _loanApplicationsService.GetLoanApplicationSearch());
        }

        [HttpPost("SearchLoanApplication")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SearchLoanApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SearchResult<LoanApplicationSearchResults>))]
        public async Task<IActionResult> SearchLoanApplication(LoanApplicationSearch request)
        {
            return this.Ok(await _loanApplicationsService.SearchLoanApplication(request));
        }

        #endregion

        #region Loan Application

        [HttpGet("CreateLoanApplication")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "CreateLoanApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationDto))]
        public async Task<IActionResult> CreateLoanApplication()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanApplication());
        }

        [HttpPost("SaveLoanApplication")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SaveLoanApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationDto))]
        public async Task<IActionResult> SaveLoanApplication(LoanApplicationDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplication(request));
        }

        [HttpGet("OpenLoanApplication")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "OpenLoanApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationDto))]
        public async Task<IActionResult> OpenLoanApplication([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanApplication(loanApplicationId));
        }

        #endregion

        #region Loan Application CheckList

        [HttpGet("LoadLoanApplicationCheckList")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "LoadLoanApplicationCheckList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationCheckListSectionDto))]
        public async Task<IActionResult> LoadLoanApplicationCheckList([FromQuery] long loanApplicationId)
        {
            var result = await _loanApplicationsService.LoadLoanApplicationCheckList(loanApplicationId);
            return this.Ok(result);
        }

        [HttpPost("SaveLoanApplicationCheckList")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SaveLoanApplicationCheckList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationCheckListSectionDto))]
        public async Task<IActionResult> SaveLoanApplicationCheckList(LoanApplicationCheckListDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplicationCheckList(request));
        }

        #endregion

        #region Loan Application Documents

        [HttpGet("OpenLoanApplicationDocuments")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "OpenLoanApplicationDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationDocumentsSectionDto))]
        public async Task<IActionResult> OpenLoanApplicationDocuments([FromQuery] long loanApplicationDocumentId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanApplicationDocument(loanApplicationDocumentId));
        }

        [HttpGet("LoadLoanApplicationDocuments")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "LoanApplicationDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationDocumentsSectionDto))]
        public async Task<IActionResult> LoadLoanApplicationDocuments([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.LoadLoanApplicationDocuments(loanApplicationId));
        }

        [HttpPost("SaveLoanApplicationDocuments")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SaveLoanApplicationDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> SaveLoanApplicationDocument(UploadLoanApplicationDocumentDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplicationDocument(request));
        }

        #endregion

        #region Loan Application Fees

        [HttpGet("LoadLoanApplicationFees")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "LoadLoanApplicationFees")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationFeesSectionDto))]
        public async Task<IActionResult> LoadLoanApplicationFees([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.LoadLoanApplicationFees(loanApplicationId));
        }

        [HttpPost("SaveLoanApplicationFees")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SaveLoanApplicationFees")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationFeesSectionDto))]
        public async Task<IActionResult> SaveLoanApplicationFees(LoanApplicationFeesDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplicationFees(request));
        }

        #endregion

        #region Loan Application Notes

        [HttpGet("CreateLoanApplicationNotes")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "CreateLoanApplicationNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApplicationNotesDetail))]
        public async Task<IActionResult> CreateLoanApplicationNotes([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.CreateLoanApplicationNotes(loanApplicationId));
        }

        [HttpPost("SaveLoanApplicationNotes")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SaveLoanApplicationNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApplicationNotesDetail))]
        public async Task<IActionResult> SaveLoanApplicationNotes(ApplicationNotesDetail request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplicationNotes(request));
        }

        [HttpGet("LoadLoanApplicationNotes")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "LoadLoanApplicationNotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApplicationNotesDetailSectionDto))]
        public async Task<IActionResult> LoadLoanApplicationNotes([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.LoadLoanApplicationNotes(loanApplicationId));
        }

        #endregion

        #region Screen Access , Self and Reassign

        [HttpGet("GetScreenAccess")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "GetScreenAccess")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ScreenAccess))]
        public async Task<IActionResult> GetScreenAccess([FromQuery] long loanApplicationId)
        {
            return this.Ok(await _loanApplicationsService.GetScreenAccess(loanApplicationId));
        }

        [HttpPost("SelfAssign")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "SelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApplicationAssignedOfficer))]
        public async Task<IActionResult> SelfAssign(ApplicationAssignedOfficer request)
        {
            return this.Ok(await _loanApplicationsService.SelfAssign(request));
        }

        [HttpPost("ReAssign")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "ReAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApplicationAssignedOfficer))]
        public async Task<IActionResult> ReAssign(ApplicationAssignedOfficer request)
        {
            return this.Ok(await _loanApplicationsService.ReAssign(request));
        }

        [HttpGet("GetAllAssignedOfficersDDL")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "GetAllAssignedOfficersDDL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetAllAssignedOfficersDDL([FromQuery] string statusValue, string branchValue)
        {
            return this.Ok(await _loanApplicationsService.GetAllAssignedOfficersDDL(statusValue, branchValue));
        }

        #endregion

        #region Calculations

        [HttpPost("CalculateMonthlyLoanRepaymentAmount")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "CalculateMonthlyLoanRepaymentAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(decimal))]
        public async Task<IActionResult> CalculateMonthlyLoanRepaymentAmount(MonthlyEMICalculationDto request)
        {
            return this.Ok(await _loanApplicationsService.CalculateMonthlyLoanRepaymentAmount(request));
        }

        [HttpPost("CreateLoanAmortization")]
        [SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "CreateLoanAmortization")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DocumentResultDto))]
        public async Task<IActionResult> CreateLoanAmortization(LoanAmortizationInputsDto request)
        {

            var result = await _loanApplicationsService.CreateLoanAmortization(request);
            if (result.Msg != null && result.Msg.HasError)
            {
                return this.Ok(result);
            }
            return this.File(result.Byte.ToArray(), result.FileType);
        }
        #endregion

        #region Loan Application Progressive Payment

        [HttpGet("CreateLoanApplicationProgressivePayment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationProgressivePayment" }, Summary = "CreateLoanApplicationProgressivePayment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicationProgressivePaymentDto))]
        public async Task<IActionResult> CreateLoanApplicationProgressivePayment()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanApplicationProgressivePayment());
        }

        #endregion

        #region Loan Applicant

        [HttpGet("GetLoanApplicantInitialData")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "GetLoanApplicantInitialData")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]

        public async Task<IActionResult> GetLoanApplicantInitialData()
        {

            return this.Ok(await _loanApplicationsService.GetLoanApplicantInitialDataAsync());

        }

        [HttpGet("CreateLoanApplicant")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "CreateLoanApplicant")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantWithAddressDto))]

        public async Task<IActionResult> CreateLoanApplicant()
        {

            return this.Ok(await _loanApplicationsService.CreateLoanApplicant());

        }

        [HttpPost("SaveLoanApplicant")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "SaveLoanApplicant")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantWithAddressDto))]

        public async Task<IActionResult> SaveLoanApplicant(LoanApplicantWithAddressDto request)
        {

            return this.Ok(await _loanApplicationsService.SaveLoanApplicant(request));

        }

        [HttpGet("OpenLoanApplicant")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "OpenLoanApplicant")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantWithAddressDto))]

        public async Task<IActionResult> OpenLoanApplicant([FromQuery] long loanApplicantId)
        {

            return this.Ok(await _loanApplicationsService.OpenLoanApplicant(loanApplicantId));

        }

        [HttpDelete("DeleteLoanApplicant")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "DeleteLoanApplicant")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]

        public async Task<IActionResult> DeleteLoanApplicant([FromQuery] long loanApplicantId)
        {

            return this.Ok(await _loanApplicationsService.DeleteLoanApplicant(loanApplicantId));

        }

        [HttpGet("LoadLoanApplicant")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "LoadLoanApplicant")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantSectionDto))]

        public async Task<IActionResult> LoadLoanApplicant([FromQuery] long loanApplicationId)
        {

            return this.Ok(await _loanApplicationsService.LoadLoanApplicant(loanApplicationId));

        }

        #endregion

        #region LoanApplicantEducation

        [HttpGet("CreateLoanApplicantEducation")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "CreateLoanApplicantEducation")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEducationDto))]

        public async Task<IActionResult> CreateLoanApplicantEducation()
        {

            return this.Ok(await _loanApplicationsService.CreateLoanApplicantEducation());

        }

        [HttpPost("SaveLoanApplicantEducation")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "SaveLoanApplicantEducation")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEducationDto))]

        public async Task<IActionResult> SaveLoanApplicantEducation(LoanApplicantEducationDto request)
        {

            return this.Ok(await _loanApplicationsService.SaveLoanApplicantEducation(request));

        }

        [HttpGet("OpenLoanApplicantEducation")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "OpenLoanApplicantEducation")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEducationDto))]

        public async Task<IActionResult> OpenLoanApplicantEducation([FromQuery] long loanApplicantEducationId)
        {

            return this.Ok(await _loanApplicationsService.OpenLoanApplicantEducation(loanApplicantEducationId));

        }

        [HttpDelete("DeleteLoanApplicantEducation")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "DeleteLoanApplicantEducation")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]

        public async Task<IActionResult> DeleteLoanApplicantEducation([FromQuery] long loanApplicantEducationId)
        {

            return this.Ok(await _loanApplicationsService.DeleteLoanApplicantEducation(loanApplicantEducationId));

        }

        [HttpGet("LoadLoanApplicantEducation")]

        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "LoadLoanApplicantEducation")]

        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEducationSectionDto))]

        public async Task<IActionResult> LoadLoanApplicantEducation([FromQuery] long loanApplicantId)
        {

            return this.Ok(await _loanApplicationsService.LoadLoanApplicantEducation(loanApplicantId));

        }

        #endregion

        #region LoanApplicantEmployment

        [HttpGet("CreateLoanApplicantEmployment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "CreateLoanApplicantEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEmploymentDto))]
        public async Task<IActionResult> CreateLoanApplicantEmployment()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanApplicantEmployment());
        }

        [HttpPost("SaveLoanApplicantEmployment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "SaveLoanApplicantEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEmploymentDto))]
        public async Task<IActionResult> SaveLoanApplicantEmployment(LoanApplicantEmploymentDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanApplicantEmployment(request));
        }

        [HttpGet("OpenLoanApplicantEmployment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "OpenLoanApplicantEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEmploymentDto))]
        public async Task<IActionResult> OpenLoanApplicantEmployment([FromQuery] long loanApplicantEmploymentId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanApplicantEmployment(loanApplicantEmploymentId));
        }

        [HttpDelete("DeleteLoanApplicantEmployment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "DeleteLoanApplicantEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SuccessResponse))]
        public async Task<IActionResult> DeleteLoanApplicantEmployment([FromQuery] long loanApplicantEmploymentId)
        {
            return this.Ok(await _loanApplicationsService.DeleteLoanApplicantEmployment(loanApplicantEmploymentId));
        }


        [HttpGet("LoadLoanApplicantEmployment")]
        [SwaggerOperation(Tags = new[] { "LoanApplicant" }, Summary = "LoadLoanApplicantEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanApplicantEmploymentSectionDto))]
        public async Task<IActionResult> LoadLoanApplicantEmployment([FromQuery] long loanApplicantId)
        {
            return this.Ok(await _loanApplicationsService.LoadLoanApplicantEmployment(loanApplicantId));
        }

        #endregion

        #region LoanApplicationDetails

        [HttpGet("GetLoanApplicationDetailsInitialData")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "GetLoanApplicationDetailsInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        public async Task<IActionResult> GetLoanApplicationDetailsInitialData()
        {
            return this.Ok(await _loanApplicationsService.GetLoanApplicationDetailsInitialData());
        }

        #region LoanEducationApplicationDetail
        [HttpGet("CreateLoanEducationApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanEducationApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEducationApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanEducationApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanEducationApplicationDetail());
        }

        [HttpPost("SaveLoanEducationApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanEducationApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEducationApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanEducationApplicationDetail(LoanEducationApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanEducationApplicationDetail(request));
        }

        [HttpGet("OpenLoanEducationApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanEducationApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanEducationApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanEducationApplicationDetail([FromQuery] long loanEducationApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanEducationApplicationDetail(loanEducationApplicationDetailId));
        }
        #endregion

        #region LoanHousingApplicationDetail
        [HttpGet("CreateLoanHousingApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanHousingApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanHousingApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanHousingApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanHousingApplicationDetail());
        }

        [HttpPost("SaveLoanHousingApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanHousingApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanHousingApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanHousingApplicationDetail(LoanHousingApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanHousingApplicationDetail(request));
        }

        [HttpGet("OpenLoanHousingApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanHousingApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanHousingApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanHousingApplicationDetail([FromQuery] long loanHousingApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanHousingApplicationDetail(loanHousingApplicationDetailId));
        }
        #endregion

        #region LoanMedicalApplicationDetail
        [HttpGet("CreateLoanMedicalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanMedicalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMedicalApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanMedicalApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanMedicalApplicationDetail());
        }

        [HttpPost("SaveLoanMedicalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanMedicalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMedicalApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanMedicalApplicationDetail(LoanMedicalApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanMedicalApplicationDetail(request));
        }

        [HttpGet("OpenLoanMedicalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanMedicalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanMedicalApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanMedicalApplicationDetail([FromQuery] long loanMedicalApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanMedicalApplicationDetail(loanMedicalApplicationDetailId));
        }
        #endregion

        #region LoanPersonalApplicationDetail
        [HttpGet("CreateLoanPersonalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanPersonalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanPersonalApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanPersonalApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanPersonalApplicationDetail());
        }

        [HttpPost("SaveLoanPersonalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanPersonalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanPersonalApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanPersonalApplicationDetail(LoanPersonalApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanPersonalApplicationDetail(request));
        }

        [HttpGet("OpenLoanPersonalApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanPersonalApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanPersonalApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanPersonalApplicationDetail([FromQuery] long loanPersonalApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanPersonalApplicationDetail(loanPersonalApplicationDetailId));
        }
        #endregion

        #region LoanVehicleApplicationDetail
        [HttpGet("CreateLoanVehicleApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanVehicleApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanVehicleApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanVehicleApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanVehicleApplicationDetail());
        }

        [HttpPost("SaveLoanVehicleApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanVehicleApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanVehicleApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanVehicleApplicationDetail(LoanVehicleApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanVehicleApplicationDetail(request));
        }

        [HttpGet("OpenLoanVehicleApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanVehicleApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanVehicleApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanVehicleApplicationDetail([FromQuery] long loanPersonalApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanVehicleApplicationDetail(loanPersonalApplicationDetailId));
        }
        #endregion

        #region LoanBusinessApplicationDetail
        [HttpGet("CreateLoanBusinessApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanBusinessApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanBusinessApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanBusinessApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanBusinessApplicationDetail());
        }

        [HttpPost("SaveLoanBusinessApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanBusinessApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanBusinessApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanBusinessApplicationDetail(LoanBusinessApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanBusinessApplicationDetail(request));
        }

        [HttpGet("OpenLoanBusinessApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanBusinessApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanBusinessApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanBusinessApplicationDetail([FromQuery] long loanBusinessApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanBusinessApplicationDetail(loanBusinessApplicationDetailId));
        }
        #endregion

        #region LoanAgricultureApplicationDetail
        [HttpGet("CreateLoanAgricultureApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "CreateLoanAgricultureApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanAgricultureApplicationDetailDto))]
        public async Task<IActionResult> CreateLoanAgricultureApplicationDetail()
        {
            return this.Ok(await _loanApplicationsService.CreateLoanAgricultureApplicationDetail());
        }

        [HttpPost("SaveLoanAgricultureApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "SaveLoanAgricultureApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanAgricultureApplicationDetailDto))]
        public async Task<IActionResult> SaveLoanAgricultureApplicationDetail(LoanAgricultureApplicationDetailDto request)
        {
            return this.Ok(await _loanApplicationsService.SaveLoanAgricultureApplicationDetail(request));
        }

        [HttpGet("OpenLoanAgricultureApplicationDetail")]
        [SwaggerOperation(Tags = new[] { "LoanApplicationDetails" }, Summary = "OpenLoanAgricultureApplicationDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanBusinessApplicationDetailDto))]
        public async Task<IActionResult> OpenLoanAgricultureApplicationDetail([FromQuery] long loanAgricultureApplicationDetailId)
        {
            return this.Ok(await _loanApplicationsService.OpenLoanAgricultureApplicationDetail(loanAgricultureApplicationDetailId));
        }
        #endregion
        #endregion

        #region Loan Account

        //[HttpGet("GetLoanApplicationInitialData")]
        //[SwaggerOperation(Tags = new[] { "LoanApplication" }, Summary = "GetLoanApplicationInitialData")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DDLData))]
        //public async Task<IActionResult> GetLoanAccountInitialData()
        //{
        //    var response = await _loanAccountService.
        //        return Ok(response);
        //}

        #endregion

    }
}

