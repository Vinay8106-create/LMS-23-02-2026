using Finance.Domain;
using Galaxy.Application;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IRemittanceRepo : IRepository<Remittance>
    {
        Task<Remittances> GetRemittancesByReceiptIdAsync(long Id);

        Task<Remittance> InsertAsync(Remittance remittance);
        Task<Remittance> UpdateAsync(RemittanceDto request);
        Task<bool> IsPolicyUsedInOtherReceipt(long remittanceId, long policyId, long receiptId);
        //Task<decimal?> GetRemittanceTotalAllocatedAmount(long remittanceID);
        //Task<List<Remittance>> GetPendingAllocationsAsync();
        Task<bool> ValidateHigherOfficer(string metadataName);
        //Task<bool> IsInvoiceUsedInOtherReceipt(long remittanceId, long invoiceId, long receiptId);
        Task<RemittanceAllocations> GetRemittanceAllocationsAsync(long receiptId);
        Task<int> GetMaxRemittanceSequenceAsync(long? receiptId);
    }
}
