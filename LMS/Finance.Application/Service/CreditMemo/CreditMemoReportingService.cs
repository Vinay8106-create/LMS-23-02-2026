using AutoMapper;
using Finance.Interfaces;
using Galaxy.Dto;
using LMS.Dto;
using LMS.Utility;

namespace Finance.Application
{
    public class CreditMemoReportingService : ICreditMemoReportingService
    {
        protected readonly IFinanceUow _financeUow;
        protected readonly IMapper _mapper;

        public CreditMemoReportingService(IFinanceUow financeUow, IMapper mapper)
        {
            _financeUow = financeUow;
            _mapper = mapper;
        }

        #region DownloadCreditMemoResultsAsExcel
        public virtual async Task<ByteResponse> DownloadCreditMemoResultsAsExcel(CreditMemoSearchDto creditMemoSearch)
        {
            var result = await _financeUow.CreditMemoSearchRepo.SearchAsync(creditMemoSearch);

            if (result?.Items == null || result.Items.Count == 0)
            {
                return await CreateErrorResponse(0);
            }

            var columnMappings = new Dictionary<string, string>();

            columnMappings = new Dictionary<string, string>
                    {
                        {"CREDITMEMOREFNO","Credit Memo Ref No"},
                        {"MEMBERNAME","Member Name" },
                        {"REMITTANCEID","Remittance No" },
                        {"CREDITMEMODATE","Credit Memo Date" },
                        {"CURRENCYDESCRIPTION","Currency"},
                        {"CREDITMEMOAMOUNT","Credit Memo Amount" },
                        {"AVAILABLEAMOUNT","Available Amount"},
                        {"STATUSDESCRIPTION","Status" },
                    };

            var dataTable = FileWrapper.ConvertListObjectToDataTable(result.Items);
            var basePath = await _financeUow.ConfigMetaDataRepo.GetConfigMetadataValueByIdAndConstantAndMetadataName(1, string.Empty, string.Empty) ?? string.Empty;

            var excelRequest = new ExcelExportRequest
            {
                ScreenName = "Credit Memo",
                FolderPath = "Credit Memo",
                BasePath = basePath,
                ColumnMappings = columnMappings,
                Data = dataTable
            };

            var response = FileWrapper.GenerateExcelFile(excelRequest);

            return response.GeneratedFile?.Length > 0
                ? new ByteResponse
                {
                    ByteData = response.GeneratedFile,
                    ContentType = FileWrapper.file_type_excel,
                    FileName = response.FileName
                }
                : await CreateErrorResponse(0);
        }

        private async Task<ByteResponse> CreateErrorResponse(int messageNo)
        {
            var errorMessage = _mapper.Map<uMessageDto>(await _financeUow.MessageRepo.GetMessageByNo(messageNo));
            return new ByteResponse { Msg = new AppMessage { ErrorMessage = new List<uMessageDto> { errorMessage } } };
        }

        #endregion
    }
}
