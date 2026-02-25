using AutoMapper;
using Finance.Interfaces;
using Galaxy.Domain.Exceptions;
using Galaxy.Dto;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using LMS.Dto;
using LMS.Utility;
using System.Net;

namespace Finance.Application
{
    public class RefundRequestSearchService : IRefundRequestSearchService
    {
        protected readonly IFinanceUow _FinanceUow;
        protected readonly IMapper _mapper;
        public RefundRequestSearchService(IFinanceUow financeUow, IMapper mapper)
        {
            _FinanceUow = financeUow;
            _mapper = mapper;
        }

        public async Task<DDLData> GetRefundRequestSearchInitialData()
        {
            Dictionary<int, string> keyValueMappings = new Dictionary<int, string>
            {
                { FinanceConstants.RefundRequest.RefundRequestType.Id, "DDLRefundRequestType" },
                { FinanceConstants.RefundRequest.RefundRequestStatus.Refund_Request_Status_Id, "DDLRefundRequestStatus" },
                { LmsCommonConstants.Currency.Id, "DDLRefundCurrency" }
            };
            DDLData dDLData = new DDLData();
            List<DDL> task = await _FinanceUow.ConfigValueRepo.LoadConfigDDLs(keyValueMappings);
            dDLData.data.AddRange(task);
            return dDLData;
        }

        public async Task<RefundRequestSearchDto> GetRefundRequestSearch()
        {
            return new RefundRequestSearchDto { Ascending = false };
        }

        public async Task<SearchResult<RefundRequestSearchResultDto>> SearchRefundRequest(RefundRequestSearchDto refundRequestSearch)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(refundRequestSearch, nameof(refundRequestSearch));
                if (string.IsNullOrEmpty(refundRequestSearch.OrderByColumnName))
                {
                    refundRequestSearch.OrderByColumnName = nameof(RefundRequestSearchResultDto.RefundRequestId);
                }
                var result = await _FinanceUow.RefundRequestSearchRepo.SearchAsync(refundRequestSearch);
                if (result != null)
                {
                    result.Msg ??= new AppMessage();

                    result.Msg.InfoMessage = result.TotalCount > 0
                        ? _mapper.Map(await _FinanceUow.MessageRepo.GetMessageByNo(4, result.TotalCount), result.Msg.InfoMessage)
                        : _mapper.Map(await _FinanceUow.MessageRepo.GetMessageByNo(3), result.Msg.InfoMessage);
                    return result;
                }
                return new SearchResult<RefundRequestSearchResultDto>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ByteResponse> GenarateRefundRequestSearchResultsAsExcel(RefundRequestSearchDto refundRequestSearch)
        {
            return await GenerateExportFileAsync(refundRequestSearch, isExcel: true);
        }

        private async Task<ByteResponse> GenerateExportFileAsync(RefundRequestSearchDto request, bool isExcel)
        {
            var items = await _FinanceUow.RefundRequestSearchRepo.SearchAsync(request);
            var dataTable = FileWrapper.ConvertListObjectToDataTable(items.Items);
            var basePath = await GetAttachmentBasePathAsync();

            var exportRequest = new ExcelExportRequest
            {
                ScreenName = "RefundRequest",
                FolderPath = "RefundRequest",
                BasePath = basePath,
                ColumnMappings = GetRefundRequestColumnMappings(),
                Data = dataTable
            };

            var response = isExcel
                ? FileWrapper.GenerateExcelFile(exportRequest)
                : FileWrapper.GenerateExcelFile(exportRequest);

            if (response.GeneratedFile?.Length > 0)
            {
                return new ByteResponse
                {
                    ByteData = response.GeneratedFile,
                    ContentType = isExcel ? FileWrapper.file_type_excel : FileWrapper.file_type_pdf,
                    FileName = response.FileName
                };
            }

            throw new BusinessException(
                $"{(isExcel ? "Excel" : "Pdf")} Cannot be Generated Right Now. Please Contact Admin",
                HttpStatusCode.InternalServerError
            );
        }

        private async Task<string> GetAttachmentBasePathAsync() =>
        await _FinanceUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(
            CommonConstants.BasePathConfiguration.Id,
            CommonConstants.BasePathConfiguration.AttachmentFolderPathConstants,
                "AttachmentFolder"
            ) ?? string.Empty;

        private Dictionary<string, string> GetRefundRequestColumnMappings() => new()
        {
            { "REFUNDREQUESTREFNO", "Refund Request No" },
            { "MemberNo", "Member Ref No" },
            { "MemberNAME", "Member Name" },
            { "REQUESTEDDATE", "Request Date" },
            { "REQUESTEDBY", "Requested By" },
            { "TOTALREFUNDAMOUNT", "Total Refund Amount" },
            { "REFUNDCURRENCY", "Refund Currency" },
            { "STATUS", "Status" }
        };
    }
}
