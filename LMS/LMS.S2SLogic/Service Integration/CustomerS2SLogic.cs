using Common.HttpClient;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using Galaxy.Utility;
using LMS.Dto;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace LMS.S2SLogic
{
    public class CustomerS2SLogic
    {
        private readonly string AdminEndPoint = "CustomerEndPoint";
        public readonly IHttpServiceClient _IHttpServiceClient;
        public readonly HttpServiceRequest _HttpServiceRequest;
        public CustomerS2SLogic(IHttpServiceClient httpServiceClient, BaseRequestProfile baseRequestProfile, IConfiguration configuration)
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

        #region GetCustomerInfoByCustomerId
        public async Task<CustomerInfoDto> GetCustomerInfoByCustomerId(long? CustomerId)
        {
            try
            {
                _HttpServiceRequest.RoutePath = "/api/Customer/GetCustomerInfoByCustomerId";
                _HttpServiceRequest.QueryString = $"?CustomerId={CustomerId}";

                return await _IHttpServiceClient.GetAsync<CustomerInfoDto>(_HttpServiceRequest);
            }
            catch
            {
                throw new BusinessException("Customer Service Is Down. Please Try Again Later",
                    HttpStatusCode.ServiceUnavailable);
            }
        }
        #endregion

        #region GetMemberInfoByMemberNo
        public async Task<CustomerInfoDto> GetCustomerInfoByCustomerNo(string CustomerNo)
        {
            try
            {
                _HttpServiceRequest.RoutePath = "/api/Customer/GetCustomerInfoByCustomerNo";
                _HttpServiceRequest.QueryString = $"?MemberNo={CustomerNo}";

                return await _IHttpServiceClient.GetAsync<CustomerInfoDto>(_HttpServiceRequest);
            }
            catch
            {
                throw new BusinessException("Customer Service Is Down. Please Try Again Later",
                    HttpStatusCode.ServiceUnavailable);
            }
        }
        #endregion
    }
}
