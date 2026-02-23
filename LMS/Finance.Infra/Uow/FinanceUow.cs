using AutoMapper;
using Finance.Interfaces;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Runtime.Infra.Repositary;
using Galaxy.Workflow.Template.Application;
using Galaxy.Workflow.Template.Infra.Repository;
using ITGAcc.Integration.Application;
using ITGAcc.Integration.Infra;
using LMS.Persistence;
using LMS.S2SLogic;
using Master.Application;
using Master.Infra;

namespace Finance.Infra
{
    public class FinanceUow : ITGUow, IFinanceUow, IBaseAccountsUow
    {
        private readonly LmsDbContext _context;
        private readonly BaseRequestProfile _baseRequestProfile;
        private readonly IMapper _mapper;
        private readonly IServiceProvider _provider;
        private readonly IS2SLogic s2SLogic;
        public FinanceUow(LmsDbContext context, BaseRequestProfile baseRequestProfile, IMapper mapper, IServiceProvider provider, IS2SLogic s2SLogic) : base(context, baseRequestProfile)
        {
            _context = context;
            _baseRequestProfile = baseRequestProfile;
            _mapper = mapper;
            _provider = provider;
            this.s2SLogic = s2SLogic;
        }

        #region Cash Counter

        private ICashCounterRepo _CashCounterRepo;
        private ICashCounterSearchRepo _CashCounterSearchRepo;
        private ICashCounterNotesRepo _CashCounterNotesRepo;
        private ICashCounterEmailHistoryRepo _CashCounterEmailHistoryRepo;
        private ICashCounterStatusHistoryRepo _CashCounterStatusHistoryRepo;
        private ICashCounterAssignedCashierHistoryRepo _CashCounterAssignedCashierHistoryRepo;
        private ICashCounterAssignedCashierRepo _CashCounterAssignedCashierRepo;
        private ICashCounterAssignedOfficerHistoryRepo _CashCounterAssignedOfficerHistoryRepo;
        private ICashierSearchRepo _CashierSearchRepo;
        private ICashCounterTimingRepo _CashCounterTimingRepo;
        private ICashCounterDepositBookSearchRepo _CashCounterDepositBookSearchRepo;

        public ICashCounterRepo CashCounterRepo => _CashCounterRepo ?? new CashCounterRepo(_context, _provider, _baseRequestProfile);
        public ICashCounterSearchRepo CashCounterSearchRepo => _CashCounterSearchRepo ?? new CashCounterSearchRepo(_context);
        public ICashCounterNotesRepo CashCounterNotesRepo => _CashCounterNotesRepo ?? new CashCounterNotesRepo(_context);
        public ICashCounterEmailHistoryRepo CashCounterEmailHistoryRepo => _CashCounterEmailHistoryRepo ?? new CashCounterEmailHistoryRepo(_context);
        public ICashCounterStatusHistoryRepo CashCounterStatusHistoryRepo => _CashCounterStatusHistoryRepo ?? new CashCounterStatusHistoryRepo(_context);
        public ICashCounterAssignedCashierHistoryRepo CashCounterAssignedCashierHistoryRepo => _CashCounterAssignedCashierHistoryRepo ?? new CashCounterAssignedCashierHistoryRepo(_context);
        public ICashCounterAssignedOfficerHistoryRepo CashCounterAssignedOfficerHistoryRepo => _CashCounterAssignedOfficerHistoryRepo ?? new CashCounterAssignedOfficerHistoryRepo(_context);
        public ICashCounterAssignedCashierRepo CashCounterAssignedCashierRepo => _CashCounterAssignedCashierRepo ?? new CashCounterAssignedCashierRepo(_context, _provider);
        public ICashierSearchRepo CashierSearchRepo => _CashierSearchRepo ?? new CashierSearchRepo(_context);
        public ICashCounterTimingRepo CashCounterTimingRepo => _CashCounterTimingRepo ?? new CashCounterTimingRepo(_context, _provider);
        public ICashCounterDepositBookSearchRepo CashCounterDepositBookSearchRepo => _CashCounterDepositBookSearchRepo ?? new CashCounterDepositBookSearchRepo(_context);

        #endregion

        #region Deposit Book

        private IDepositBookRepo _DepositBookRepo;
        private IDepositBookChequeDetailRepo _DepositBookChequeDetailRepo;
        private IDepositBookNotesRepo _DepositBookNotesRepo;
        private IDepositBookSummaryDenominationRepo _DepositBookSummaryDenominationRepo;
        private IDepositBookSummaryRepo _DepositBookSummaryRepo;
        private IDepositBookStatusHistoryRepo _DepositBookStatusHistoryRepo;
        private IDepositBookEmailHistoryRepo _DepositBookEmailHistoryRepo;
        private IDepositBookSearchRepo _DepositBookSearchRepo;
        private IDepositBookReceiptSearchRepo _DepositBookReceiptSearchRepo;

        public IDepositBookRepo DepositBookRepo => _DepositBookRepo ?? new DepositBookRepo(_context, _provider);
        public IDepositBookChequeDetailRepo DepositBookChequeDetailRepo => _DepositBookChequeDetailRepo ?? new DepositBookChequeDetailRepo(_context, _provider);
        public IDepositBookEmailHistoryRepo DepositBookEmailHistoryRepo => _DepositBookEmailHistoryRepo ?? new DepositBookEmailHistoryRepo(_context);
        public IDepositBookNotesRepo DepositBookNotesRepo => _DepositBookNotesRepo ?? new DepositBookNotesRepo(_context);
        public IDepositBookSummaryDenominationRepo DepositBookSummaryDenominationRepo => _DepositBookSummaryDenominationRepo ?? new DepositBookSummaryDenominationRepo(_context);
        public IDepositBookSummaryRepo DepositBookSummaryRepo => _DepositBookSummaryRepo ?? new DepositBookSummaryRepo(_context, _provider);
        public IDepositBookStatusHistoryRepo DepositBookStatusHistoryRepo => _DepositBookStatusHistoryRepo ?? new DepositBookStatusHistoryRepo(_context);
        public IDepositBookSearchRepo DepositBookSearchRepo => _DepositBookSearchRepo ?? new DepositBookSearchRepo(_context);
        public IDepositBookReceiptSearchRepo DepositBookReceiptSearchRepo => _DepositBookReceiptSearchRepo ?? new DepositBookReceiptSearchRepo(_context);

        #endregion

        #region Receipt

        private IReceiptRepo? _ReceiptRepo;
        private IRemittanceRepo? _RemittanceRepo;
        private IReceiptDetailRepo? _ReceiptDetailRepo;
        private IReceiptSearchRepo? _ReceiptSearchRepo;
        private IReceiptStatusHistoryRepo? _ReceiptStatusHistoryRepo;

        public IReceiptRepo ReceiptRepo => _ReceiptRepo ?? new ReceiptRepo(_context, _mapper, _provider, requestProfile);
        public IRemittanceRepo RemittanceRepo => _RemittanceRepo ?? new RemittanceRepo(_context, _mapper, _provider, requestProfile, s2SLogic);
        public IReceiptDetailRepo ReceiptDetailRepo => _ReceiptDetailRepo ?? new ReceiptDetailRepo(_context, _mapper, _provider);
        public IReceiptSearchRepo ReceiptSearchRepo => _ReceiptSearchRepo ?? new ReceiptSearchRepo(_context);
        public IReceiptStatusHistoryRepo ReceiptStatusHistoryRepo => _ReceiptStatusHistoryRepo ?? new ReceiptStatusHistoryRepo(_context);


        #endregion

        #region Credit Memo

        private ICreditMemoRepo _CreditMemoRepo;
        private ICreditMemoNotesRepo _CreditMemoNotesRepo;
        private ICreditMemoStatusHistoryRepo _CreditMemoStatusHistoryRepo;
        private ICreditMemoEmailHistoryRepo _CreditMemoEmailHistoryRepo;
        private ICreditMemoAssignedOfficerHistoryRepo _CreditMemoAssignedOfficerHistoryRepo;
        private ICreditMemoSearchRepo? _CreditMemoSearchRepo;

        public ICreditMemoRepo CreditMemoRepo => _CreditMemoRepo ?? new CreditMemoRepo(_context, _mapper, requestProfile);
        public ICreditMemoSearchRepo CreditMemoSearchRepo => _CreditMemoSearchRepo ?? new CreditMemoSearchRepo(_context);
        public ICreditMemoNotesRepo CreditMemoNotesRepo => _CreditMemoNotesRepo ?? new CreditMemoNotesRepo(_context);
        public ICreditMemoStatusHistoryRepo CreditMemoStatusHistoryRepo => _CreditMemoStatusHistoryRepo ?? new CreditMemoStatusHistoryRepo(_context);
        public ICreditMemoEmailHistoryRepo CreditMemoEmailHistoryRepo => _CreditMemoEmailHistoryRepo ?? new CreditMemoEmailHistoryRepo(_context);
        public ICreditMemoAssignedOfficerHistoryRepo CreditMemoAssignedOfficerHistoryRepo => _CreditMemoAssignedOfficerHistoryRepo ?? new CreditMemoAssignedOfficerHistoryRepo(_context);

        #endregion

        #region RemittanceAllocation

        private IRemittanceAllocationRepo? _RemittanceAllocationRepo;
        private IRemittanceAllocationBatchRepo _remittanceAllocationBatchRepo;
        private IRemittanceAllocationBatchStatusHistoryRepo _remittanceAllocationBatchStatusHistoryRepo;
        private IRemittanceAllocationBatchMessageRepo _remittanceAllocationBatchMessageRepo;

        public IRemittanceAllocationRepo RemittanceAllocationRepo => _RemittanceAllocationRepo ?? new RemittanceAllocationRepo(_context, _mapper, _provider);
        public IRemittanceAllocationBatchRepo remittanceAllocationBatchRepo => _remittanceAllocationBatchRepo ??= new RemittanceAllocationBatchRepo(_context);
        public IRemittanceAllocationBatchStatusHistoryRepo remittanceAllocationBatchStatusHistoryRepo => _remittanceAllocationBatchStatusHistoryRepo ??= new RemittanceAllocationBatchStatusHistoryRepo(_context);
        public IRemittanceAllocationBatchMessageRepo remittanceAllocationBatchMessageRepo => _remittanceAllocationBatchMessageRepo ??= new RemittanceAllocationBatchMessageRepo(_context);

        #endregion

        #region Refund Request

        private IRefundRequestRepo _RefundRequestRepo;
        private IRefundRequestDetailRepo _RefundRequestDetailRepo;
        private IRefundRequestPaymentRepo _RefundRequestPaymentRepo;
        private IRefundRequestPaymentBankRepo _RefundRequestPaymentBankRepo;
        private IRefundRequestNotesRepo _RefundRequestNotesRepo;
        private IRefundRequestAssignedOfficerHistoryRepo _RefundRequestAssignedOfficerHistoryRepo;
        private IRefundRequestStatusHistoryRepo _RefundRequestStatusHistoryRepo;
        private IRefundRequestEmailHistoryRepo _RefundRequestEmailHistoryRepo;
        private IRefundRequestSearchRepo _RefundRequestSearchRepo;

        public IRefundRequestRepo RefundRequestRepo => _RefundRequestRepo ?? new RefundRequestRepo(_context, _provider);
        public IRefundRequestDetailRepo RefundRequestDetailRepo => _RefundRequestDetailRepo ?? new RefundRequestDetailRepo(_context, _provider);
        public IRefundRequestPaymentRepo RefundRequestPaymentRepo => _RefundRequestPaymentRepo ?? new RefundRequestPaymentRepo(_context, _provider);
        public IRefundRequestPaymentBankRepo RefundRequestPaymentBankRepo => _RefundRequestPaymentBankRepo ?? new RefundRequestPaymentBankRepo(_context, _provider);
        public IRefundRequestNotesRepo RefundRequestNotesRepo => _RefundRequestNotesRepo ?? new RefundRequestNotesRepo(_context, _mapper, requestProfile);
        public IRefundRequestAssignedOfficerHistoryRepo RefundRequestAssignedOfficerHistoryRepo => _RefundRequestAssignedOfficerHistoryRepo ?? new RefundRequestAssignedOfficerHistoryRepo(_context);
        public IRefundRequestStatusHistoryRepo RefundRequestStatusHistoryRepo => _RefundRequestStatusHistoryRepo ?? new RefundRequestStatusHistoryRepo(_context);
        public IRefundRequestEmailHistoryRepo RefundRequestEmailHistoryRepo => _RefundRequestEmailHistoryRepo ?? new RefundRequestEmailHistoryRepo(_context, _mapper, requestProfile);
        public IRefundRequestSearchRepo RefundRequestSearchRepo => _RefundRequestSearchRepo ?? new RefundRequestSearchRepo(_context);

        #endregion

        #region Master

        private IAddressRepo _addressRepo;
        private IPhotoFileRepo _photoFileRepo;
        private IDocumentFileRepo _documentFileRepo;
        private ICustomerRepo _CustomerRepo;
        private ICustomerBankRepo _CustomerBankRepo;
        private IBankRepo _BankRepo;
        private ICustomerSearchRepo _CustomerSearchRepo;
        private IVendorRepo _VendorRepo;
        private IVendorContactRepo _VendorContactRepo;
        private IVendorBankDetailRepo _VendorBankDetailRepo;
        private IVendorSearchRepo _VendorSearchRepo;

        public IAddressRepo AddressRepo => _addressRepo ?? new AddressRepo(_context, _provider);
        public IPhotoFileRepo PhotoFileRepo => _photoFileRepo ?? new PhotoFileRepo(_context, _provider);
        public IDocumentFileRepo DocumentFileRepo => _documentFileRepo ?? new DocumentFileRepo(_context, _provider);
        public ICustomerRepo CustomerRepo => _CustomerRepo ??= new CustomerRepo(_context, _mapper);
        public ICustomerBankRepo CustomerBankRepo => _CustomerBankRepo ??= new CustomerBankRepo(_context, _mapper);    ///// 
        public IBankRepo BankRepo => _BankRepo ??= new BankRepo(_context, _mapper);
        public ICustomerSearchRepo CustomerSearchRepo => _CustomerSearchRepo ??= new CustomerSearchRepo(_context);
        public IVendorRepo VendorRepo => _VendorRepo ??= new VendorRepo(_context, _mapper);
        public IVendorContactRepo VendorContactRepo => _VendorContactRepo ??= new VendorContactRepo(_context, _mapper);
        public IVendorBankDetailRepo VendorBankDetailRepo => _VendorBankDetailRepo ??= new VendorBankDetailRepo(_context, _mapper);
        public IVendorSearchRepo VendorSearchRepo => _VendorSearchRepo ??= new VendorSearchRepo(_context);
        #endregion

        #region Penalty Waiver

        private IPenaltyWaiverRequestAssignedOfficerRepo? _PenaltyWaiverRequestAssignedOfficerRepo;
        private IPenaltyWaiverRequestDetailRepo? _PenaltyWaiverRequestDetailRepo;
        private IPenaltyWaiverRequestDocumentRepo? _PenaltyWaiverRequestDocumentRepo;
        private IPenaltyWaiverRequestEmailHistoryRepo? _PenaltyWaiverRequestEmailHistoryRepo;
        private IPenaltyWaiverRequestNotesRepo? _PenaltyWaiverRequestNotesRepo;
        private IPenaltyWaiverRequestRepo? _PenaltyWaiverRequestRepo;
        private IPenaltyWaiverRequestStatusHistoryRepo? _PenaltyWaiverRequestStatusHistoryRepo;
        private IPenaltyWaiverSearchRepo? _PenaltyWaiverSearchRepo;

        public IPenaltyWaiverRequestAssignedOfficerRepo PenaltyWaiverRequestAssignedOfficerRepo => _PenaltyWaiverRequestAssignedOfficerRepo ?? new PenaltyWaiverRequestAssignedOfficerRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestDetailRepo PenaltyWaiverRequestDetailRepo => _PenaltyWaiverRequestDetailRepo ?? new PenaltyWaiverRequestDetailRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestDocumentRepo PenaltyWaiverRequestDocumentRepo => _PenaltyWaiverRequestDocumentRepo ?? new PenaltyWaiverRequestDocumentRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestEmailHistoryRepo PenaltyWaiverRequestEmailHistoryRepo => _PenaltyWaiverRequestEmailHistoryRepo ?? new PenaltyWaiverRequestEmailHistoryRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestNotesRepo PenaltyWaiverRequestNotesRepo => _PenaltyWaiverRequestNotesRepo ?? new PenaltyWaiverRequestNotesRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestRepo PenaltyWaiverRequestRepo => _PenaltyWaiverRequestRepo ?? new PenaltyWaiverRequestRepo(_context, _mapper, _provider);
        public IPenaltyWaiverRequestStatusHistoryRepo PenaltyWaiverRequestStatusHistoryRepo => _PenaltyWaiverRequestStatusHistoryRepo ?? new PenaltyWaiverRequestStatusHistoryRepo(_context, _mapper, _provider);
        public IPenaltyWaiverSearchRepo PenaltyWaiverSearchRepo => _PenaltyWaiverSearchRepo ?? new PenaltyWaiverRequestSearchRepo(_context);

        #endregion

        #region Change Receipt

        private IChangeReceiptRepo _ChangeReceiptRepo;
        private IChangeReceiptStatusHistoryRepo _ChangeReceiptStatusHistoryRepo;
        private IChangeRemittanceRepo _ChangeRemittanceRepo;
        private IChangeReceiptEmailHistoryRepo _ChangeReceiptEmailHistoryRepo;
        private IChangeReceiptDetailRepo _ChangeReceiptDetailRepo;
        private IChangeReceiptAssignedOfficerHistoryRepo _ChangeReceiptAssignedOfficerHistoryRepo;
        private IChangeReceiptNotesRepo _ChangeReceiptNotesRepo;
        private IChangeReceiptSearchRepo _ChangeReceiptSearchRepo;

        public IChangeReceiptRepo ChangeReceiptRepo => _ChangeReceiptRepo ?? new ChangeReceiptRepo(_context, _mapper, _provider);
        public IChangeReceiptStatusHistoryRepo ChangeReceiptStatusHistoryRepo => _ChangeReceiptStatusHistoryRepo ?? new ChangeReceiptStatusHistoryRepo(_context, _mapper, _provider);
        public IChangeRemittanceRepo ChangeRemittanceRepo => _ChangeRemittanceRepo ?? new ChangeRemittanceRepo(_context, _mapper, s2SLogic, _provider);
        public IChangeReceiptEmailHistoryRepo ChangeReceiptEmailHistoryRepo => _ChangeReceiptEmailHistoryRepo ?? new ChangeReceiptEmailHistoryRepo(_context, _mapper, _provider);
        public IChangeReceiptDetailRepo ChangeReceiptDetailRepo => _ChangeReceiptDetailRepo ?? new ChangeReceiptDetailRepo(_context, _mapper, _provider);
        public IChangeReceiptAssignedOfficerHistoryRepo ChangeReceiptAssignedOfficerHistoryRepo => _ChangeReceiptAssignedOfficerHistoryRepo ?? new ChangeReceiptAssignedOfficerHistoryRepo(_context, _mapper, _provider);
        public IChangeReceiptNotesRepo ChangeReceiptNotesRepo => _ChangeReceiptNotesRepo ?? new ChangeReceiptNotesRepo(_context, _mapper, _provider);
        public IChangeReceiptSearchRepo ChangeReceiptSearchRepo => _ChangeReceiptSearchRepo ?? new ChangeReceiptSearchRepo(_context);

        #endregion


        #region Tax

        private ITaxRepo? _TaxRepo;
        private ITaxSearchRepo? _TaxSearchRepo;
        private ITaxHistoryRepo? _TaxHistoryRepo;

        public ITaxRepo TaxRepo => _TaxRepo ?? new TaxRepo(_context, _mapper, _provider);
        public ITaxSearchRepo TaxSearchRepo => _TaxSearchRepo ?? new TaxSearchRepo(_context);
        public ITaxHistoryRepo TaxHistoryRepo => _TaxHistoryRepo ?? new TaxHistoryRepo(_context, _mapper, _provider);

        #endregion

        #region Account Uow

        public IAccCompanyOtherDetailRepo _AccCompanyOtherDetailRepo;
        public IAccCompanyRepo _AccCompanyRepo;
        public IAccCompanyBranchRepo _AccCompanyBranchRepo;
        public IAccCompanyFiscalYearRepo _AccCompanyFiscalYearRepo;

        // --- Added for Finance\LedgerTransaction ---
        public IAccLedgerTransactionRepo _AccLedgerTransactionRepo;
        public IAccLedgerTransactionSearchRepo _AccLedgerTransactionSearchRepo;
        public IAccLedgerTransactionDetailRepo _AccLedgerTransactionDetailRepo;
        public IAccLedgerTransactionDetailAttributeRepo _AccLedgerTransactionDetailAttributeRepo;

        public IAccExchangeRateRepo _AccExchangeRateRepo;

        public IAccTaxRepo _AccTaxRepo;
        public IAccTaxHistoryRepo _AccTaxHistoryRepo;

        // --- Added for Finance\Ledger ---
        public IAccLedgerRepo _AccLedgerRepo;
        public IAccGroupRepo _AccGroupRepo;

        public IAccLedgerBranchAccessRepo _AccLedgerBranchAccessRepo;
        public IAccLedgerTransactionSearchWithRBRepo _AccLedgerTransactionSearchWithRBRepo;

        public IAccCompanyOtherDetailRepo AccCompanyOtherDetailRepo => _AccCompanyOtherDetailRepo ??= new AccCompanyOtherDetailRepo(_context, _mapper);
        public IAccCompanyRepo AccCompanyRepo => _AccCompanyRepo ??= new AccCompanyRepo(_context, _mapper);
        public IAccCompanyBranchRepo AccCompanyBranchRepo => _AccCompanyBranchRepo ??= new AccCompanyBranchRepo(_context, _mapper);
        public IAccCompanyFiscalYearRepo AccCompanyFiscalYearRepo => _AccCompanyFiscalYearRepo ??= new AccCompanyFiscalYearRepo(_context, _mapper);


        // --- Added for Finance\LedgerTransaction ---
        public IAccLedgerTransactionRepo AccLedgerTransactionRepo => _AccLedgerTransactionRepo ??= new AccLedgerTransactionRepo(_context, _mapper);
        public IAccLedgerTransactionSearchRepo AccLedgerTransactionSearchRepo => _AccLedgerTransactionSearchRepo ??= new AccLedgerTransactionSearchRepo(_context, _mapper);
        public IAccLedgerTransactionDetailRepo AccLedgerTransactionDetailRepo => _AccLedgerTransactionDetailRepo ??= new AccLedgerTransactionDetailRepo(_context, _mapper);
        public IAccLedgerTransactionDetailAttributeRepo AccLedgerTransactionDetailAttributeRepo => _AccLedgerTransactionDetailAttributeRepo ??= new AccLedgerTransactionDetailAttributeRepo(_context, _mapper);

        public IAccTaxRepo AccTaxRepo => _AccTaxRepo ??= new AccTaxRepo(_context, _mapper);
        public IAccTaxHistoryRepo AccTaxHistoryRepo => _AccTaxHistoryRepo ??= new AccTaxHistoryRepo(_context, _mapper);

        public IAccExchangeRateRepo AccExchangeRateRepo => _AccExchangeRateRepo ??= new AccExchangeRateRepo(_context, _mapper);

        // --- Added for Finance\Ledger ---
        public IAccLedgerRepo AccLedgerRepo => _AccLedgerRepo ??= new AccLedgerRepo(_context, _mapper);

        //group
        public IAccGroupRepo AccGroupRepo => _AccGroupRepo ??= new AccGroupRepo(_context, _mapper);
        public IAccLedgerBranchAccessRepo AccLedgerBranchAccessRepo => _AccLedgerBranchAccessRepo ??= new AccLedgerBranchAccessRepo(_context, _mapper);

        public IAccLedgerTransactionSearchWithRBRepo AccLedgerTransactionSearchWithRBRepo => _AccLedgerTransactionSearchWithRBRepo ??= new AccLedgerTransactionSearchWithRBRepo(_context, _mapper);

        #endregion

        #region Workflow Runtime Module Repos

        private IWorkflowRepo? _workflowRepo;
        private IWorkflowStatusHistoryRepo? _workflowStatusHistoryRepo;
        private IWorkflowStepEscalationRepo? _workflowStepEscalationRepo;
        private IWorkflowElementStepRepo? _workflowElementStepRepo;
        private IWorkflowElementStepEmailHistoryRepo? _workflowElementStepEmailHistoryRepo;
        private IWorkflowElementStepAssignedHistoryRepo? _workflowElementStepAssignedHistoryRepo;
        private IWorkflowElementStepStatusHistoryRepo? _workflowElementStepStatusHistoryRepo;
        private IWorkflowInstanceRepo? _workflowInstanceRepo;


        /// <summary>
        /// Workflow Runtime Module Repos  ********* Begins
        /// </summary>
        public IWorkflowRepo WorkflowRepo => _workflowRepo ??= new WorkflowRepo(_context, _provider);
        public IWorkflowStatusHistoryRepo WorkflowStatusHistoryRepo => _workflowStatusHistoryRepo ??= new WorkflowStatusHistoryRepo(_context);
        public IWorkflowStepEscalationRepo WorkflowStepEscalationRepo => _workflowStepEscalationRepo ??= new WorkflowStepEscalationRepo(_context);
        public IWorkflowElementStepRepo WorkflowElementStepRepo => _workflowElementStepRepo ??= new WorkflowElementStepRepo(_context, _provider);
        public IWorkflowElementStepEmailHistoryRepo WorkflowElementStepEmailHistoryRepo => _workflowElementStepEmailHistoryRepo ??= new WorkflowElementStepEmailHistoryRepo(_context);
        public IWorkflowElementStepAssignedHistoryRepo WorkflowElementStepAssignedHistoryRepo => _workflowElementStepAssignedHistoryRepo ??= new WorkflowElementStepAssignedHistoryRepo(_context, _provider);
        public IWorkflowElementStepStatusHistoryRepo WorkflowElementStepStatusHistoryRepo => _workflowElementStepStatusHistoryRepo ??= new WorkflowElementStepStatusHistoryRepo(_context);
        public IWorkflowInstanceRepo WorkflowInstanceRepo => _workflowInstanceRepo ??= new WorkflowInstanceRepo(_context);

        /// Workflow Runtime Module Repos  ********* Ends  
        /// 


        /// <summary>
        /// Workflow Template Module Repos  ********* Begins
        /// </summary>
        private IElementMasterRepo? _ElementMasterRepo;
        private IElementMasterPropertiesRepo? _ElementMasterPropertiesRepo;
        private IWorkflowTemplateRepo? _WorkflowTemplateRepo;
        private IWorkflowSetRepo? _WorkflowSetRepo;
        private IWorkflowTemplateElementRepo? _WorkflowTemplateElementRepo;
        private IWorkflowTemplateElementPropertiesRepo? _WorkflowTemplateElementPropertiesRepo;
        private IWorkflowTemplateConfigRepo? _workflowTemplateConfigRepo;


        public IElementMasterRepo ElementMasterRepo => _ElementMasterRepo ??= new ElementMasterRepo(_context);
        public IElementMasterPropertiesRepo ElementMasterPropertiesRepo => _ElementMasterPropertiesRepo ??= new ElementMasterPropertiesRepo(_context);
        public IWorkflowTemplateRepo WorkflowTemplateRepo => _WorkflowTemplateRepo ??= new WorkflowTemplateRepo(_context);
        public IWorkflowSetRepo WorkflowSetRepo => _WorkflowSetRepo ??= new WorkflowSetRepo(_context);
        public IWorkflowTemplateElementRepo WorkflowTemplateElementRepo => _WorkflowTemplateElementRepo ??= new WorkflowTemplateElementRepo(_context);
        public IWorkflowTemplateElementPropertiesRepo WorkflowTemplateElementPropertiesRepo => _WorkflowTemplateElementPropertiesRepo ??= new WorkflowTemplateElementPropertiesRepo(_context);
        public IWorkflowTemplateConfigRepo WorkflowTemplateConfigRepo => _workflowTemplateConfigRepo ??= new WorkflowTemplateConfigRepo(_context);

        /// Workflow Template Module Repos  ********* Ends  

        #endregion

    }
}