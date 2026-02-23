using Finance.Domain;
using ITGAcc.Integration.Infra;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence
{
    public static class FinanceModelRegistrar
    {
        public static void RegisterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            RegisterCashCounterEntityForModelCreation(modelBuilder);
            RegisterAssignedCashierEntityForModelCreation(modelBuilder);
            RegisterDepositBookEntityForModelCreation(modelBuilder);
            RegisterTaxEntityForModelCreation(modelBuilder);
            RegisterCreditMemoEntityForModelCreation(modelBuilder);
            RegisterViewsForSearch(modelBuilder);
            RegisterReceiptEntityForModelCreation(modelBuilder);
            RegisterRefundRequestEntityForModelCreation(modelBuilder);
            RegisterChangeReceiptForModelCreation(modelBuilder);
            RegisterPenaltyWaiverForModelCreation(modelBuilder);
            modelBuilder.RegisterAccIntegrationModelBuilders();
        }

        private static void RegisterCashCounterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new CashCounterConfiguration().Configure(modelBuilder.Entity<CashCounter>());
            new CashCounterAssignedOfficerHistoryConfiguration().Configure(modelBuilder.Entity<CashCounterAssignedOfficerHistory>());
            new CashCounterEmailHistoryConfiguration().Configure(modelBuilder.Entity<CashCounterEmailHistory>());
            new CashCounterNotesConfiguration().Configure(modelBuilder.Entity<CashCounterNotes>());
            new CashCounterStatusHistoryConfiguration().Configure(modelBuilder.Entity<CashCounterStatusHistory>());
            new CashCounterTimingConfiguration().Configure(modelBuilder.Entity<CashCounterTiming>());
        }

        private static void RegisterAssignedCashierEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new CashCounterAssignedCashierConfiguration().Configure(modelBuilder.Entity<CashCounterAssignedCashier>());
            new CashCounterAssignedCashierHistoryConfiguration().Configure(modelBuilder.Entity<CashCounterAssignedCashierHistory>());
        }

        public static void RegisterDepositBookEntityForModelCreation(ModelBuilder modelBuilder) //////////////
        {
            new DepositBookConfiguration().Configure(modelBuilder.Entity<DepositBook>());
            new DepositBookSummaryDenominationConfiguration().Configure(modelBuilder.Entity<DepositBookSummaryDenomination>());
            new DepositBookSummaryConfiguration().Configure(modelBuilder.Entity<DepositBookSummary>());
            new DepositBookChequeDetailConfiguration().Configure(modelBuilder.Entity<DepositBookChequeDetail>());
            new DepositBookNotesConfiguration().Configure(modelBuilder.Entity<DepositBookNotes>());
            new DepositBookEmailHistoryConfiguration().Configure(modelBuilder.Entity<DepositBookEmailHistory>());
            new DepositBookStatusHistoryConfiguration().Configure(modelBuilder.Entity<DepositBookStatusHistory>());
        }

        public static void RegisterTaxEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new TaxConfiguration().Configure(modelBuilder.Entity<Tax>());
            new TaxHistoryConfiguration().Configure(modelBuilder.Entity<TaxHistory>());
        }

        private static void RegisterCreditMemoEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new CreditMemoConfiguration().Configure(modelBuilder.Entity<CreditMemo>());
            new CreditMemoAssignedOfficerHistoryConfiguration().Configure(modelBuilder.Entity<CreditMemoAssignedOfficerHistory>());
            new CreditMemoEmailHistoryConfiguration().Configure(modelBuilder.Entity<CreditMemoEmailHistory>());
            new CreditMemoNotesConfiguration().Configure(modelBuilder.Entity<CreditMemoNotes>());
            new CreditMemoStatusHistoryConfiguration().Configure(modelBuilder.Entity<CreditMemoStatusHistory>());
        }

        private static void RegisterViewsForSearch(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DepositBookSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_DepositBookSearch");
            });
            modelBuilder.Entity<DepositBookReceiptSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_DepositBookReceiptSearch");
            });
            modelBuilder.Entity<CashierSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_CashierSearch");
            });
            modelBuilder.Entity<ChangeReceiptSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_ChangeReceiptSearch");
            });
            modelBuilder.Entity<CashCounterDepositBookViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_CashCounterDepositBookSearch");
            });
            modelBuilder.Entity<TaxSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_TaxSearch");
            });
            modelBuilder.Entity<CreditMemoViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_CreditMemoSearch");
            });
            modelBuilder.Entity<ReceiptSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_ReceiptSearch");
            });
            modelBuilder.Entity<RefundRequestSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_RefundRequestSearch");
            });
            modelBuilder.Entity<InvoiceSearchViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_InvoiceSearch");
            });
            modelBuilder.Entity<PenaltyWaiverViewModel>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_PenaltyWaiverSearch");
            });
            modelBuilder.Entity<VwCashCounterSearch>(entity => {
                entity.HasNoKey();
                entity.ToView("vw_CashCounterSearch");
            });
        }

        private static void RegisterReceiptEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new ReceiptConfiguration().Configure(modelBuilder.Entity<Receipt>());
            new ReceiptDetailConfiguration().Configure(modelBuilder.Entity<ReceiptDetail>());
            new RemittanceConfiguration().Configure(modelBuilder.Entity<Remittance>());
            new ReceiptStatusHistoryConfiguration().Configure(modelBuilder.Entity<ReceiptStatusHistory>());
            new RemittanceAllocationConfiguration().Configure(modelBuilder.Entity<RemittanceAllocation>());
        }

        private static void RegisterRefundRequestEntityForModelCreation(ModelBuilder modelBuilder)
        {
            new RefundRequestConfiguration().Configure(modelBuilder.Entity<RefundRequest>());
            new RefundRequestAssignedOfficerHistoryConfiguration().Configure(modelBuilder.Entity<RefundRequestAssignedOfficerHistory>());
            new RefundRequestDetailConfiguration().Configure(modelBuilder.Entity<RefundRequestDetail>());
            new RefundRequestEmailHistoryConfiguration().Configure(modelBuilder.Entity<RefundRequestEmailHistory>());
            new RefundRequestPaymentBankConfiguration().Configure(modelBuilder.Entity<RefundRequestPaymentBank>());
            new RefundRequestPaymentConfiguration().Configure(modelBuilder.Entity<RefundRequestPayment>());
            new RefundRequestStatusHistoryConfiguration().Configure(modelBuilder.Entity<RefundRequestStatusHistory>());
            new RefundRequestNotesConfiguration().Configure(modelBuilder.Entity<RefundRequestNotes>());
        }

        private static void RegisterChangeReceiptForModelCreation(ModelBuilder modelBuilder)
        {
            new ChangeReceiptConfiguration().Configure(modelBuilder.Entity<ChangeReceipt>());
            new ChangeRemittanceConfiguration().Configure(modelBuilder.Entity<ChangeRemittance>());
            new ChangeReceiptDetailConfiguration().Configure(modelBuilder.Entity<ChangeReceiptDetail>());
            new ChangeReceiptNotesConfiguration().Configure(modelBuilder.Entity<ChangeReceiptNotes>());
            new ChangeReceiptAssignedOfficerHistoryConfiguration().Configure(modelBuilder.Entity<ChangeReceiptAssignedOfficerHistory>());
            new ChangeReceiptStatusHistoryConfiguration().Configure(modelBuilder.Entity<ChangeReceiptStatusHistory>());
            new ChangeReceiptEmailHistoryConfiguration().Configure(modelBuilder.Entity<ChangeReceiptEmailHistory>());
        }

        private static void RegisterPenaltyWaiverForModelCreation(ModelBuilder modelBuilder)
        {
            new PenaltyWaiverRequestAssignedOfficerConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequestAssignedOfficer>());
            new PenaltyWaiverRequestConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequest>());
            new PenaltyWaiverRequestDetailConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequestDetail>());
            new PenaltyWaiverRequestDocumentConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequestDocument>());
            new PenaltyWaiverRequestEmailHistoryConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequestEmailHistory>());
            new PenaltyWaiverRequestNotesConfiguration().Configure(modelBuilder.Entity<PenaltyWaiverRequestNotes>());
        }
    }
}
