using Galaxy.Utility;
using LMS.Dto;
using LMS.Utility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Finance.Application {
    public class FinanceTemplateService {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public FinanceTemplateService(HttpClient httpClient, IConfiguration configuration) {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(configuration.GetConfigurationFromAppSettings("TemplateExecutionURL"));
            _configuration = configuration;
        }

        public async Task<byte[]> GetViewReceiptByteDataAsync(ViewReceiptDto request, CancellationToken ct = default) {
            var jsonSettings = new JsonSerializerSettings {
                DateTimeZoneHandling = DateTimeZoneHandling.Unspecified
            };

            var result = await TemplateWrapper.PostJsonForBinaryAsync(_httpClient, _configuration.GetConfigurationFromAppSettings("ViewReceipt"), request, jsonSettings, ct);

            if (result.IsSuccess) return result.Content;

            throw new Exception(result.Error);
        }

        //public async Task<byte[]> GetViewInvoiceByteDataAsync(MemberPolicyDto request, CancellationToken ct = default)
        //{
        //    var jsonSettings = new JsonSerializerSettings
        //    {
        //        DateTimeZoneHandling = DateTimeZoneHandling.Unspecified
        //    };

        //    var templateURL = _configuration.GetConfigurationFromAppSettings("invoice_template");
        //    var result = await TemplateWrapper.PostJsonForBinaryAsync(_httpClient, "invoice_template", request, jsonSettings, ct);

        //    if (result.IsSuccess) return result.Content;

        //    throw new Exception(result.Error);
        //}
    }
}
