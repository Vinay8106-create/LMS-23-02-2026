using LMS.Dto;

namespace Finance.Interfaces
{
    public interface ICreditMemoReportingService
    {
        Task<ByteResponse> DownloadCreditMemoResultsAsExcel(CreditMemoSearchDto creditMemoSearch);
    }
}
