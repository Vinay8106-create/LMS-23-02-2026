using Galaxy.Application;
using ITGAcc.Integration.Application;

namespace Finance.Interfaces
{
    public interface IFinanceUow : IUow, IBaseAccountsUow
    {

        #region Cash Counter
        ICashCounterRepo CashCounterRepo { get; }
        ICashCounterSearchRepo CashCounterSearchRepo { get; }
        ICashCounterNotesRepo CashCounterNotesRepo { get; }
        ICashCounterEmailHistoryRepo CashCounterEmailHistoryRepo { get; }
        ICashCounterStatusHistoryRepo CashCounterStatusHistoryRepo { get; }
        ICashCounterAssignedOfficerHistoryRepo CashCounterAssignedOfficerHistoryRepo { get; }
        ICashCounterTimingRepo CashCounterTimingRepo { get; }
        ICashCounterDepositBookSearchRepo CashCounterDepositBookSearchRepo { get; }
        #endregion

        #region Assigned Cashier
        ICashierSearchRepo CashierSearchRepo { get; }
        ICashCounterAssignedCashierRepo CashCounterAssignedCashierRepo { get; }
        ICashCounterAssignedCashierHistoryRepo CashCounterAssignedCashierHistoryRepo { get; }
        #endregion

        #region Deposit Book
        IDepositBookRepo DepositBookRepo { get; }
        IDepositBookChequeDetailRepo DepositBookChequeDetailRepo { get; }
        IDepositBookEmailHistoryRepo DepositBookEmailHistoryRepo { get; }
        IDepositBookNotesRepo DepositBookNotesRepo { get; }
        IDepositBookSummaryDenominationRepo DepositBookSummaryDenominationRepo { get; }
        IDepositBookSummaryRepo DepositBookSummaryRepo { get; }
        IDepositBookStatusHistoryRepo DepositBookStatusHistoryRepo { get; }
        IDepositBookSearchRepo DepositBookSearchRepo { get; }
        IDepositBookReceiptSearchRepo DepositBookReceiptSearchRepo { get; }
        #endregion

        #region Receipt
        IReceiptSearchRepo ReceiptSearchRepo { get; }
        IReceiptRepo ReceiptRepo { get; }
        IReceiptDetailRepo ReceiptDetailRepo { get; }
        IReceiptStatusHistoryRepo ReceiptStatusHistoryRepo { get; }
        IRemittanceRepo RemittanceRepo { get; }
        #endregion

        #region Tax
        ITaxSearchRepo TaxSearchRepo { get; }
        ITaxRepo TaxRepo { get; }
        ITaxHistoryRepo TaxHistoryRepo { get; }
        #endregion

        #region Credit Memo
        ICreditMemoSearchRepo CreditMemoSearchRepo { get; }
        ICreditMemoRepo CreditMemoRepo { get; }
        ICreditMemoNotesRepo CreditMemoNotesRepo { get; }
        ICreditMemoStatusHistoryRepo CreditMemoStatusHistoryRepo { get; }
        ICreditMemoEmailHistoryRepo CreditMemoEmailHistoryRepo { get; }
        ICreditMemoAssignedOfficerHistoryRepo CreditMemoAssignedOfficerHistoryRepo { get; }

        #endregion

        #region Remittance Allocation
        IRemittanceAllocationRepo RemittanceAllocationRepo { get; }
        IRemittanceAllocationBatchRepo remittanceAllocationBatchRepo { get; }
        IRemittanceAllocationBatchStatusHistoryRepo remittanceAllocationBatchStatusHistoryRepo { get; }
        IRemittanceAllocationBatchMessageRepo remittanceAllocationBatchMessageRepo { get; }


        #endregion

        #region Refund Request
        IRefundRequestRepo RefundRequestRepo { get; }
        IRefundRequestDetailRepo RefundRequestDetailRepo { get; }
        IRefundRequestPaymentRepo RefundRequestPaymentRepo { get; }
        IRefundRequestPaymentBankRepo RefundRequestPaymentBankRepo { get; }
        IRefundRequestNotesRepo RefundRequestNotesRepo { get; }
        IRefundRequestAssignedOfficerHistoryRepo RefundRequestAssignedOfficerHistoryRepo { get; }
        IRefundRequestStatusHistoryRepo RefundRequestStatusHistoryRepo { get; }
        IRefundRequestEmailHistoryRepo RefundRequestEmailHistoryRepo { get; }
        IRefundRequestSearchRepo RefundRequestSearchRepo { get; }

        #endregion

        #region Change Receipt
        IChangeReceiptRepo ChangeReceiptRepo { get; }
        IChangeRemittanceRepo ChangeRemittanceRepo { get; }
        IChangeReceiptDetailRepo ChangeReceiptDetailRepo { get; }
        IChangeReceiptStatusHistoryRepo ChangeReceiptStatusHistoryRepo { get; }
        IChangeReceiptAssignedOfficerHistoryRepo ChangeReceiptAssignedOfficerHistoryRepo { get; }
        IChangeReceiptEmailHistoryRepo ChangeReceiptEmailHistoryRepo { get; }
        IChangeReceiptNotesRepo ChangeReceiptNotesRepo { get; }
        IChangeReceiptSearchRepo ChangeReceiptSearchRepo { get; }

        #endregion

        #region Penalty Waiver Request
        IPenaltyWaiverRequestAssignedOfficerRepo PenaltyWaiverRequestAssignedOfficerRepo { get; }
        IPenaltyWaiverRequestDetailRepo PenaltyWaiverRequestDetailRepo { get; }
        IPenaltyWaiverRequestDocumentRepo PenaltyWaiverRequestDocumentRepo { get; }
        IPenaltyWaiverRequestEmailHistoryRepo PenaltyWaiverRequestEmailHistoryRepo { get; }
        IPenaltyWaiverRequestNotesRepo PenaltyWaiverRequestNotesRepo { get; }
        IPenaltyWaiverRequestRepo PenaltyWaiverRequestRepo { get; }
        IPenaltyWaiverRequestStatusHistoryRepo PenaltyWaiverRequestStatusHistoryRepo { get; }
        IPenaltyWaiverSearchRepo PenaltyWaiverSearchRepo { get; }
        #endregion
    }
}
