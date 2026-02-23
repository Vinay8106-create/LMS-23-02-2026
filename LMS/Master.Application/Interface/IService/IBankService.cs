using LMS.Dto;

namespace Master.Application
{
    public interface IBankService
    {
        Task<BankDto> CreateBank();
        Task<BankDto> SaveBankAsync(BankDto request);
        Task<BankDto> GetBankByIdAsync(long bankId);
        Task<SuccessResponse> DeleteBankAsync(long bankId);
    }
}
