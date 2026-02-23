using Finance.Domain;
using LMS.Dto;

namespace Finance.Interfaces
{
    public interface IReceiptHelper
    {
        Task GetAdditionalInformationsAsync<T>(T receipt) where T : ICommonReceiptDto;
        //Task CompleteChangeReceiptStatusFlow(ChangeReceipt changeReceipt, ChangeReceiptNotes notes);
        Task HandleReceiptModesAsync(Receipt receipt);
        Task AddOrUpdateChequeDetailAsync(Receipt receipt);
        //Task ReverseRemittanceTransactions(Receipt receipt);
        //Task ReAssignWorkFlowStep(ChangeReceipt changeReceipt, AssignedOfficerDetails request);
        //Task SelfAssignWorkFlowStep(ChangeReceipt changeReceipt, AssignedOfficerDetails request);
        //Task ReverseCreditMemoTransactions(Receipt receipt);
        //Task<T> PopulateDetailSourceInformationAsync<T>(T dto) where T : ICommonReceiptDetailDto;
        //Task<T> GetMemberInformation<T>(T receipt) where T : ICommonReceiptDto;
        Task<T> PopulateSourceInformationAsync<T>(T dto) where T : ICommonRemittanceDto;
        //Task PostCustomerTransactionAsync(Receipt receipt, List<Remittance> remittances);
        //Task PostCreditMemoTransactionsAsync(Receipt receipt, List<ReceiptDetail> receiptDetails);
        //Task<T> GetInvoiceInformationByInvoiceNo<T>(T dto, DateOnly dateTime) where T : ICommonRemittanceDto;
        //Task<T> CalculateRemittanceLogic<T>(T dto, DateOnly receiptReceivedDate) where T : ICommonRemittanceDto;
        //Task InsertChangeReceiptStatusHistory(ChangeReceipt entity);
        //Task InitiateChangeReceiptWorkflow(ChangeReceipt changeReceipt);
    }
}
