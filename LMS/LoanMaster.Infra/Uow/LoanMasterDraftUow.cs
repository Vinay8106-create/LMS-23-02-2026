using AutoMapper;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Runtime.Infra.Repositary;
using Galaxy.Workflow.Template.Application;
using Galaxy.Workflow.Template.Infra.Repository;
using LMS.Persistence;
using LoanMasterModule.Application;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftUow : ITGUow, ILoanMasterDraftUow
    {
        private readonly LmsDbContext _dbContext;
        private readonly BaseRequestProfile _baseRequestProfile;
        private readonly IServiceProvider _provider;
        private readonly IMapper _mapper;
        public LoanMasterDraftUow(LmsDbContext context, BaseRequestProfile baseRequestProfile, IServiceProvider provider, IMapper mapper) : base(context, baseRequestProfile)
        {
            _dbContext = context;
            _baseRequestProfile = baseRequestProfile;
            _provider = provider;
            _mapper = mapper;
        }
        private ILoanMasterDraftRepo? _LoanMasterDraftRepo;
        private ILoanMasterCheckListDraftRepo? _LoanMasterCheckListDraftRepo;
        private ILoanMasterDocumentDraftRepo? _LoanMasterDocumentDraftRepo;
        private ILoanMasterDraftAssignedOfficerRepo? _LoanMasterDraftAssignedOfficerRepo;
        private ILoanMasterDraftDetailRepo? _LoanMasterDraftDetailRepo;
        private ILoanMasterDraftNotesRepo? _LoanMasterDraftNotesRepo;
        private ILoanMasterDraftSearchRepo? _LoanMasterDraftSearchRepo;
        private ILoanMasterDraftStatusHistoryRepo? _LoanMasterDraftStatusHistoryRepo;
        private ILoanMasterDraftEmailHistoryRepo? _LoanMasterDraftEmailHistoryRepo;
        private ILoanMasterFeeDraftRepo? _LoanMasterFeeDraftRepo;
        private ILoanMasterAmountTypeDraftRepo? _LoanMasterAmountTypeDraftRepo;

        private ILoanMasterRepo? _LoanMasterRepo;
        private ILoanMasterSearchRepo? _LoanMasterSearchRepo;
        private ILoanMasterCheckListRepo? _LoanMasterCheckListRepo;
        private ILoanMasterDetailRepo? _LoanMasterDetailRepo;
        private ILoanMasterDocumentRepo? _LoanMasterDocumentRepo;
        private ILoanMasterFeeRepo? _LoanMasterFeeRepo;
        private ILoanMasterAmountTypeRepo? _LoanMasterAmountTypeRepo;

        // Loan Applications Repositories 
        private ILoanEligibilityCustomerRepo? _LoanEligibilityCustomerRepo;
        private ILoanEligibilityCheckRepo? _LoanEligibilityCheckRepo;
        private ILoanApplicationSearchRepo? _LoanApplicationSearchRepo;


        public ILoanMasterDraftRepo LoanMasterDraftRepo => _LoanMasterDraftRepo ??= new LoanMasterDraftRepo(_dbContext, _provider);
        public ILoanMasterCheckListDraftRepo LoanMasterCheckListDraftRepo => _LoanMasterCheckListDraftRepo ??= new LoanMasterCheckListDraftRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDocumentDraftRepo LoanMasterDocumentDraftRepo => _LoanMasterDocumentDraftRepo ??= new LoanMasterDocumentDraftRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDraftAssignedOfficerRepo LoanMasterDraftAssignedOfficerRepo => _LoanMasterDraftAssignedOfficerRepo ??= new LoanMasterDraftAssignedOfficerRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDraftDetailRepo LoanMasterDraftDetailRepo => _LoanMasterDraftDetailRepo ??= new LoanMasterDraftDetailRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDraftNotesRepo LoanMasterDraftNotesRepo => _LoanMasterDraftNotesRepo ??= new LoanMasterDraftNotesRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDraftSearchRepo LoanMasterDraftSearchRepo => _LoanMasterDraftSearchRepo ??= new LoanMasterDraftSearchRepo(_dbContext);
        public ILoanMasterDraftStatusHistoryRepo LoanMasterDraftStatusHistoryRepo => _LoanMasterDraftStatusHistoryRepo ??= new LoanMasterDraftStatusHistoryRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDraftEmailHistoryRepo LoanMasterDraftEmailHistoryRepo => _LoanMasterDraftEmailHistoryRepo ??= new LoanMasterDraftEmailHistoryRepo(_dbContext, _provider);
        public ILoanMasterFeeDraftRepo LoanMasterFeeDraftRepo => _LoanMasterFeeDraftRepo ??= new LoanMasterFeeDraftRepo(_dbContext, _provider, _mapper);
        public ILoanMasterAmountTypeDraftRepo LoanMasterAmountTypeDraftRepo => _LoanMasterAmountTypeDraftRepo ??= new LoanMasterAmountTypeDraftRepo(_dbContext, _provider, _mapper);


        public ILoanMasterRepo LoanMasterRepo => _LoanMasterRepo ??= new LoanMasterRepo(_dbContext, _provider);
        public ILoanMasterSearchRepo LoanMasterSearchRepo => _LoanMasterSearchRepo ??= new LoanMasterSearchRepo(_dbContext);
        public ILoanMasterAmountTypeRepo LoanMasterAmountTypeRepo => _LoanMasterAmountTypeRepo ??= new LoanMasterAmountTypeRepo(_dbContext, _provider, _mapper);
        public ILoanMasterCheckListRepo LoanMasterCheckListRepo => _LoanMasterCheckListRepo ??= new LoanMasterCheckListRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDocumentRepo LoanMasterDocumentRepo => _LoanMasterDocumentRepo ??= new LoanMasterDocumentRepo(_dbContext, _provider, _mapper);
        public ILoanMasterDetailRepo LoanMasterDetailRepo => _LoanMasterDetailRepo ??= new LoanMasterDetailRepo(_dbContext, _provider, _mapper);
        public ILoanMasterFeeRepo LoanMasterFeeRepo => _LoanMasterFeeRepo ??= new LoanMasterFeeRepo(_dbContext, _provider, _mapper);

        // Loan Applications Repositories  
        public ILoanEligibilityCustomerRepo LoanEligibilityCustomerRepo => _LoanEligibilityCustomerRepo ??= new LoanEligibilityCustomerRepo(_dbContext, _provider);
        public ILoanEligibilityCheckRepo LoanEligibilityCheckRepo => _LoanEligibilityCheckRepo ??= new LoanEligibilityCheckRepo(_dbContext, _provider);
        public ILoanApplicationSearchRepo LoanApplicationSearchRepo => _LoanApplicationSearchRepo ??= new LoanApplicationSearchRepo(_dbContext);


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

        private IWorkflowElementStepStatusHistoryRepo? _workflowElementStepStatusHistoryRepo;

        public IWorkflowElementStepStatusHistoryRepo WorkflowElementStepStatusHistoryRepo => _workflowElementStepStatusHistoryRepo ?? new WorkflowElementStepStatusHistoryRepo(_dbContext);

        private IWorkflowInstanceRepo? _workflowInstanceRepo;

        public IWorkflowInstanceRepo WorkflowInstanceRepo => _workflowInstanceRepo ?? new WorkflowInstanceRepo(_dbContext);

        /// Workflow Runtime Module Repos  ********* Ends  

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