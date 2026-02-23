using AutoMapper;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Runtime.Infra.Repositary;
using Galaxy.Workflow.Template.Application;
using Galaxy.Workflow.Template.Infra.Repository;
using LMS.Persistence;
using LoanMasterModule.Application;
using Master.Application;
using Master.Infra;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationUow : ITGUow, ILoanApplicationUow
    {
        private readonly LmsDbContext _dbContext;

        private readonly BaseRequestProfile _baseRequestProfile;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanApplicationUow(LmsDbContext context, BaseRequestProfile baseRequestProfile, IServiceProvider provider, IMapper mapper) : base(context, baseRequestProfile)
        {
            _dbContext = context;
            _baseRequestProfile = baseRequestProfile;
            _provider = provider;
            _mapper = mapper;
        }
        private ILoanApplicationRepo? _LoanApplicationRepo;
        private ILoanApplicationAssignedOfficerRepo? _LoanApplicationAssignedOfficerRepo;
        private ILoanApplicationEmailHistoryRepo? _LoanApplicationEmailHistoryRepo;
        private ILoanApplicationStatusHistoryRepo? _LoanApplicationStatusHistoryRepo;
        private ILoanApplicationCheckListRepo? _LoanApplicationCheckListRepo;
        private ILoanApplicationDocumentsRepo? _LoanApplicationDocumentsRepo;
        private ILoanApplicationFeesRepo? _LoanApplicationFeesRepo;
        private ILoanApplicationNotesRepo? _LoanApplicationNotesRepo;

        private ILoanAccountRepo? _LoanAccountRepo;

        private ILoanEducationApplicationDetailRepo? _LoanEducationApplicationDetailRepo;
        private ILoanHousingApplicationDetailRepo? _LoanHousingApplicationDetailRepo;
        private ILoanMedicalApplicationDetailRepo? _LoanMedicalApplicationDetailRepo;
        private ILoanPersonalApplicationDetailRepo? _LoanPersonalApplicationDetailRepo;
        private ILoanVehicleApplicationDetailRepo? _LoanVehicleApplicationDetailRepo;
        private ILoanBusinessApplicationDetailRepo? _LoanBusinessApplicationDetailRepo;
        private ILoanAgricultureApplicationDetailRepo? _LoanAgricultureApplicationDetailRepo;


        private IAddressRepo? _AddressRepo;
        private IPhotoFileRepo? _PhotoFileRepo;
        private IDocumentFileRepo? _DocumentFileRepo;
        private ICustomerRepo _CustomerRepo;
        private ICustomerBankRepo _CustomerBankRepo;
        private IBankRepo _BankRepo;
        private ICustomerSearchRepo _CustomerSearchRepo;
        private IVendorRepo _VendorRepo;
        private IVendorContactRepo _VendorContactRepo;
        private IVendorBankDetailRepo _VendorBankDetailRepo;
        private IVendorSearchRepo _VendorSearchRepo;

        private ILoanApplicantRepo? _LoanApplicantRepo;
        private ILoanApplicantEducationRepo? _LoanApplicantEducationRepo;
        private ILoanApplicantEmploymentRepo? _LoanApplicantEmploymentRepo;
        private IWorkflowElementStepStatusHistoryRepo? _workflowElementStepStatusHistoryRepo;

        public ILoanApplicationRepo LoanApplicationRepo => _LoanApplicationRepo ??= new LoanApplicationRepo(_dbContext, _provider, _mapper);
        public ILoanApplicationAssignedOfficerRepo LoanApplicationAssignedOfficerRepo => _LoanApplicationAssignedOfficerRepo ??= new LoanApplicationAssignedOfficerRepo(_dbContext, _provider);
        public ILoanApplicationEmailHistoryRepo LoanApplicationEmailHistoryRepo => _LoanApplicationEmailHistoryRepo ??= new LoanApplicationEmailHistoryRepo(_dbContext, _provider);
        public ILoanApplicationStatusHistoryRepo LoanApplicationStatusHistoryRepo => _LoanApplicationStatusHistoryRepo ??= new LoanApplicationStatusHistoryRepo(_dbContext, _provider);
        public ILoanApplicationCheckListRepo LoanApplicationCheckListRepo => _LoanApplicationCheckListRepo ??= new LoanApplicationCheckListRepo(_dbContext, _provider, _mapper);
        public ILoanApplicationDocumentsRepo LoanApplicationDocumentsRepo => _LoanApplicationDocumentsRepo ??= new LoanApplicationDocumentsRepo(_dbContext, _mapper);
        public ILoanApplicationFeesRepo LoanApplicationFeesRepo => _LoanApplicationFeesRepo ??= new LoanApplicationFeesRepo(_dbContext, _mapper);
        public ILoanApplicationNotesRepo LoanApplicationNotesRepo => _LoanApplicationNotesRepo ??= new LoanApplicationNotesRepo(_dbContext, _mapper);
        public ILoanApplicantEducationRepo LoanApplicantEducationRepo => _LoanApplicantEducationRepo ??= new LoanApplicantEducationRepo(_dbContext, _mapper);
        public ILoanApplicantEmploymentRepo LoanApplicantEmploymentRepo => _LoanApplicantEmploymentRepo ??= new LoanApplicantEmploymentRepo(_dbContext, _mapper);
        public ILoanApplicantRepo LoanApplicantRepo => _LoanApplicantRepo ?? new LoanApplicantRepo(_dbContext, _provider);


        public ILoanAccountRepo LoanAccountRepo => _LoanAccountRepo ?? new LoanAccountRepo(_dbContext);


        public ILoanEducationApplicationDetailRepo LoanEducationApplicationDetailRepo => _LoanEducationApplicationDetailRepo ??= new LoanEducationApplicationDetailRepo(_dbContext, _mapper);
        public ILoanHousingApplicationDetailRepo LoanHousingApplicationDetailRepo => _LoanHousingApplicationDetailRepo ??= new LoanHousingApplicationDetailRepo(_dbContext, _mapper);
        public ILoanMedicalApplicationDetailRepo LoanMedicalApplicationDetailRepo => _LoanMedicalApplicationDetailRepo ??= new LoanMedicalApplicationDetailRepo(_dbContext, _mapper);
        public ILoanPersonalApplicationDetailRepo LoanPersonalApplicationDetailRepo => _LoanPersonalApplicationDetailRepo ??= new LoanPersonalApplicationDetailRepo(_dbContext, _mapper);
        public ILoanVehicleApplicationDetailRepo LoanVehicleApplicationDetailRepo => _LoanVehicleApplicationDetailRepo ??= new LoanVehicleApplicationDetailRepo(_dbContext, _mapper);
        public ILoanBusinessApplicationDetailRepo LoanBusinessApplicationDetailRepo => _LoanBusinessApplicationDetailRepo ??= new LoanBusinessApplicationDetailRepo(_dbContext, _mapper);
        public ILoanAgricultureApplicationDetailRepo LoanAgricultureApplicationDetailRepo => _LoanAgricultureApplicationDetailRepo ??= new LoanAgricultureApplicationDetailRepo(_dbContext, _mapper);



        public IAddressRepo AddressRepo => _AddressRepo ??= new AddressRepo(_dbContext, _provider);
        public IPhotoFileRepo PhotoFileRepo => _PhotoFileRepo ??= new PhotoFileRepo(_dbContext, _provider);
        public IDocumentFileRepo DocumentFileRepo => _DocumentFileRepo ??= new DocumentFileRepo(_dbContext, _provider);
        public ICustomerRepo CustomerRepo => _CustomerRepo ??= new CustomerRepo(_dbContext, _mapper);   ///////    
        public ICustomerBankRepo CustomerBankRepo => _CustomerBankRepo ??= new CustomerBankRepo(_dbContext, _mapper);
        public IBankRepo BankRepo => _BankRepo ??= new BankRepo(_dbContext, _mapper);
        public ICustomerSearchRepo CustomerSearchRepo => _CustomerSearchRepo ??= new CustomerSearchRepo(_dbContext);
        public IVendorRepo VendorRepo => _VendorRepo ??= new VendorRepo(_dbContext, _mapper);
        public IVendorContactRepo VendorContactRepo => _VendorContactRepo ??= new VendorContactRepo(_dbContext, _mapper);
        public IVendorBankDetailRepo VendorBankDetailRepo => _VendorBankDetailRepo ??= new VendorBankDetailRepo(_dbContext, _mapper);
        public IVendorSearchRepo VendorSearchRepo => _VendorSearchRepo ??= new VendorSearchRepo(_dbContext);


        private IWorkflowRepo? _workflowRepo;

        public IWorkflowRepo WorkflowRepo => _workflowRepo ?? new WorkflowRepo(_dbContext, _provider);
        private IWorkflowStatusHistoryRepo? _workflowStatusHistoryRepo;
        public IWorkflowStatusHistoryRepo WorkflowStatusHistoryRepo => _workflowStatusHistoryRepo ?? new WorkflowStatusHistoryRepo(_dbContext);
        private IWorkflowStepEscalationRepo? _workflowStepEscalationRepo;
        public IWorkflowStepEscalationRepo WorkflowStepEscalationRepo => _workflowStepEscalationRepo ?? new WorkflowStepEscalationRepo(_dbContext);
        private IWorkflowElementStepRepo? _workflowElementStepRepo;
        public IWorkflowElementStepRepo WorkflowElementStepRepo => _workflowElementStepRepo ?? new WorkflowElementStepRepo(_dbContext, _provider);
        private IWorkflowElementStepEmailHistoryRepo? _workflowElementStepEmailHistoryRepo;
        public IWorkflowElementStepEmailHistoryRepo WorkflowElementStepEmailHistoryRepo => _workflowElementStepEmailHistoryRepo ?? new WorkflowElementStepEmailHistoryRepo(_dbContext);
        private IWorkflowElementStepAssignedHistoryRepo? _workflowElementStepAssignedHistoryRepo;
        public IWorkflowElementStepAssignedHistoryRepo WorkflowElementStepAssignedHistoryRepo => _workflowElementStepAssignedHistoryRepo ?? new WorkflowElementStepAssignedHistoryRepo(_dbContext, _provider);
        public IWorkflowElementStepStatusHistoryRepo WorkflowElementStepStatusHistoryRepo => _workflowElementStepStatusHistoryRepo ?? new WorkflowElementStepStatusHistoryRepo(_dbContext);
        private IWorkflowInstanceRepo? _workflowInstanceRepo;
        public IWorkflowInstanceRepo WorkflowInstanceRepo => _workflowInstanceRepo ?? new WorkflowInstanceRepo(_dbContext);




        /// <summary>

        /// Workflow Template Module Repos  ********* Begins

        /// </summary>

        private IElementMasterRepo? _ElementMasterRepo;

        public IElementMasterRepo ElementMasterRepo => _ElementMasterRepo ?? new ElementMasterRepo(_dbContext);
        private IElementMasterPropertiesRepo? _ElementMasterPropertiesRepo;
        public IElementMasterPropertiesRepo ElementMasterPropertiesRepo => _ElementMasterPropertiesRepo ?? new ElementMasterPropertiesRepo(_dbContext);
        private IWorkflowTemplateRepo? _WorkflowTemplateRepo;
        public IWorkflowTemplateRepo WorkflowTemplateRepo => _WorkflowTemplateRepo ?? new WorkflowTemplateRepo(_dbContext);
        private IWorkflowSetRepo? _WorkflowSetRepo;
        public IWorkflowSetRepo WorkflowSetRepo => _WorkflowSetRepo ?? new WorkflowSetRepo(_dbContext);
        private IWorkflowTemplateElementRepo? _WorkflowTemplateElementRepo;
        public IWorkflowTemplateElementRepo WorkflowTemplateElementRepo => _WorkflowTemplateElementRepo ?? new WorkflowTemplateElementRepo(_dbContext);
        private IWorkflowTemplateElementPropertiesRepo? _WorkflowTemplateElementPropertiesRepo;
        public IWorkflowTemplateElementPropertiesRepo WorkflowTemplateElementPropertiesRepo => _WorkflowTemplateElementPropertiesRepo ?? new WorkflowTemplateElementPropertiesRepo(_dbContext);
        private IWorkflowTemplateConfigRepo? _workflowTemplateConfigRepo;
        public IWorkflowTemplateConfigRepo WorkflowTemplateConfigRepo => _workflowTemplateConfigRepo ?? new WorkflowTemplateConfigRepo(_dbContext);
    }
}