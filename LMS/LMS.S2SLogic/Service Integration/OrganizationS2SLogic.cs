using Common.HttpClient;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Dto;
using Galaxy.Utility;
using Microsoft.Extensions.Configuration;
using System.Net;
using HttpServiceRequest = Common.HttpClient.HttpServiceRequest;

namespace LMS.S2SLogic
{
    public class OrganizationS2SLogic
    {
        private readonly string AdminEndPoint = "OrganizationEndPoint";
        public readonly IHttpServiceClient _IHttpServiceClient;
        public readonly HttpServiceRequest _HttpServiceRequest;
        public OrganizationS2SLogic(IHttpServiceClient httpServiceClient, BaseRequestProfile baseRequestProfile, IConfiguration configuration)
        {
            _IHttpServiceClient = httpServiceClient;
            _HttpServiceRequest = new HttpServiceRequest
            {
                ServiceEndpoint = AdminEndPoint,
                AccessToken = baseRequestProfile.Token,
                TenantCode = baseRequestProfile.TenantCode,
                CorrelationId = baseRequestProfile.CorrelationId,
                IsAuthorized = true,
                IsMutiTenentSolution = Convert.ToBoolean(configuration.GetConfigurationFromAppSettings("IsMutiTenentSolution"))
            };
        }
        #region GetAllOrganizationDDL
        public async Task<DDL> GetAllOrganizationDDL()
        {
            try
            {
                _HttpServiceRequest.RoutePath = "/api/Organization/GetAllOrganization";

                return await _IHttpServiceClient.GetAsync<DDL>(_HttpServiceRequest);
            }
            catch
            {
                throw new BusinessException("Organization Service Is Down. Please Try Again Later",
                    HttpStatusCode.ServiceUnavailable);
            }
        }
        #endregion

        #region GetOrganizationInfoByOrgNo
        //public async Task<OrgInfo> GetOrganizationInfoByOrgNo(string orgNo)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/GetOrganizationInfoByOrgNo";
        //        _HttpServiceRequest.QueryString = $"?OrgNo={orgNo}";

        //        return await _IHttpServiceClient.GetAsync<OrgInfo>(_HttpServiceRequest);
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Please Try Again Later",
        //            HttpStatusCode.ServiceUnavailable);
        //    }
        //}
        #endregion

        #region GetOrganizationBankDetails
        public async Task<DDL> GetOrganizationBankDetails(long orgId)
        {
            try
            {
                _HttpServiceRequest.RoutePath = "/api/Organization/GetOrganizationBankDetail";
                _HttpServiceRequest.QueryString = $"?OrganizationId={orgId}";

                return await _IHttpServiceClient.GetAsync<DDL>(_HttpServiceRequest);
            }
            catch
            {
                throw new BusinessException("Organization Service Is Down. Please Try Again Later",
                    HttpStatusCode.ServiceUnavailable);
            }
        }
        #endregion

        #region GetOrganizationInfoByOrgId
        //public async Task<OrgInfo> GetOrganizationInfoByOrgId(long id)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/Organization/GetOrganizationInfoByOrgId";
        //        _HttpServiceRequest.QueryString = $"?OrgId={id}";

        //        return await _IHttpServiceClient.GetAsync<OrgInfo>(_HttpServiceRequest);
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Please Try Again Later",
        //            HttpStatusCode.ServiceUnavailable);
        //    }
        //}
        #endregion

        #region GetListOrganizationBankDetailsByOrganizationId
        //public async Task<OrganizationBankDetailDtoLst> GetListOrganizationBankDetailsByOrganizationId(long OrganizationId)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/Organization/GetListOrganizationBankDetails";
        //        _HttpServiceRequest.QueryString = $"?OrganizationId={OrganizationId}";

        //        return await _IHttpServiceClient.GetAsync<OrganizationBankDetailDtoLst>(_HttpServiceRequest) ?? new OrganizationBankDetailDtoLst();
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Unable To Fetch Bank Details.",
        //            HttpStatusCode.ServiceUnavailable);
        //    }
        //}
        //public async Task<OrganizationBankDetailDto> GetOrganizationBankDetailById(long OrganizationBankDetailId)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/Organization/GetOrganizationBankDetailById";
        //        _HttpServiceRequest.QueryString = $"?OrganizationBankDetailId={OrganizationBankDetailId}";

        //        return await _IHttpServiceClient.GetAsync<OrganizationBankDetailDto>(_HttpServiceRequest) ?? new OrganizationBankDetailDto();
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Unable To Fetch Organization Details.",
        //             HttpStatusCode.ServiceUnavailable);
        //    }
        //}

        //public async Task<OrganizationBankDetailDto> GetOrganizationBankDetailByBankId(long BankId)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/Organization/GetOrganizationBankDetailByBankId";
        //        _HttpServiceRequest.QueryString = $"?OrganizationBankDetailId={BankId}";

        //        return await _IHttpServiceClient.GetAsync<OrganizationBankDetailDto>(_HttpServiceRequest) ?? new OrganizationBankDetailDto();
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Unable To Fetch Organization Details.",
        //             HttpStatusCode.ServiceUnavailable);
        //    }
        //}
        #endregion

        #region GetListOfOrganizationBankDetail
        //public async Task<OrganizationBankDetailDtoLst> GetListOfOrganizationBankDetail(long OrganizationId)
        //{
        //    try
        //    {
        //        _HttpServiceRequest.RoutePath = "/api/Organization/GetListOrganizationBankDetails";
        //        _HttpServiceRequest.QueryString = $"?OrganizationId={OrganizationId}";

        //        return await _IHttpServiceClient.GetAsync<OrganizationBankDetailDtoLst>(_HttpServiceRequest) ?? new OrganizationBankDetailDtoLst();
        //    }
        //    catch
        //    {
        //        throw new BusinessException("Organization Service Is Down. Unable To Fetch Bank Details.",
        //            HttpStatusCode.ServiceUnavailable);
        //    }
        //}
        #endregion
    }
}
