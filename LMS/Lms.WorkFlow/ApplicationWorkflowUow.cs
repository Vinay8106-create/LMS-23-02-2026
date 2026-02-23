using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Runtime.Infra.Repositary;
using Galaxy.Workflow.Template.Application;
using Galaxy.Workflow.Template.Infra.Repository;

namespace Lms.WorkFlow
{
    public class ApplicationWorkflowUow : ITGUow, IWorkflowRuntimeUow, IWorkflowTemplateUow
    {
        private readonly LMS.Persistence.LmsDbContext _dbcontext;
        private readonly BaseRequestProfile _requestProfile;
        private readonly IServiceProvider _provider;

        public ApplicationWorkflowUow(LMS.Persistence.LmsDbContext dbContext, BaseRequestProfile requestProfile, IServiceProvider provider) : base(dbContext, requestProfile)
        {
            _dbcontext = dbContext;
            _requestProfile = requestProfile;
            _provider = provider;
        }

        #region [ Repository Instances ]

        private IWorkflowRepo? _workflowRepo;
        private IWorkflowStatusHistoryRepo? _workflowStatusHistoryRepo;
        private IWorkflowStepEscalationRepo? _workflowStepEscalationRepo;
        private IWorkflowElementStepRepo? _workflowElementStepRepo;
        private IWorkflowElementStepEmailHistoryRepo? _workflowElementStepEmailHistoryRepo;
        private IWorkflowElementStepAssignedHistoryRepo? _workflowElementStepAssignedHistoryRepo;
        private IWorkflowElementStepStatusHistoryRepo? _workflowElementStepStatusHistoryRepo;
        private IWorkflowInstanceRepo? _workflowInstanceRepo;
        private IElementMasterRepo? _ElementMasterRepo;
        private IElementMasterPropertiesRepo? _ElementMasterPropertiesRepo;
        private IWorkflowTemplateRepo? _WorkflowTemplateRepo;
        private IWorkflowSetRepo? _WorkflowSetRepo;
        private IWorkflowTemplateElementRepo? _WorkflowTemplateElementRepo;
        private IWorkflowTemplateElementPropertiesRepo? _WorkflowTemplateElementPropertiesRepo;
        private IWorkflowTemplateConfigRepo? _workflowTemplateConfigRepo;

        #endregion

        #region [ Repository Accessors ]
        public IWorkflowRepo WorkflowRepo => _workflowRepo ?? new WorkflowRepo(_dbcontext, _provider);
        public IWorkflowStatusHistoryRepo WorkflowStatusHistoryRepo => _workflowStatusHistoryRepo ?? new WorkflowStatusHistoryRepo(_dbcontext);
        public IWorkflowStepEscalationRepo WorkflowStepEscalationRepo => _workflowStepEscalationRepo ?? new WorkflowStepEscalationRepo(_dbcontext);
        public IWorkflowElementStepRepo WorkflowElementStepRepo => _workflowElementStepRepo ?? new WorkflowElementStepRepo(_dbcontext, _provider);
        public IWorkflowElementStepEmailHistoryRepo WorkflowElementStepEmailHistoryRepo => _workflowElementStepEmailHistoryRepo ?? new WorkflowElementStepEmailHistoryRepo(_dbcontext);
        public IWorkflowElementStepAssignedHistoryRepo WorkflowElementStepAssignedHistoryRepo => _workflowElementStepAssignedHistoryRepo ?? new WorkflowElementStepAssignedHistoryRepo(_dbcontext, _provider);
        public IWorkflowElementStepStatusHistoryRepo WorkflowElementStepStatusHistoryRepo => _workflowElementStepStatusHistoryRepo ?? new WorkflowElementStepStatusHistoryRepo(_dbcontext);
        public IWorkflowInstanceRepo WorkflowInstanceRepo => _workflowInstanceRepo ?? new WorkflowInstanceRepo(_dbcontext);
        public IElementMasterRepo ElementMasterRepo => _ElementMasterRepo ?? new ElementMasterRepo(_dbcontext);
        public IElementMasterPropertiesRepo ElementMasterPropertiesRepo => _ElementMasterPropertiesRepo ?? new ElementMasterPropertiesRepo(_dbcontext);
        public IWorkflowTemplateRepo WorkflowTemplateRepo => _WorkflowTemplateRepo ?? new WorkflowTemplateRepo(_dbcontext);
        public IWorkflowSetRepo WorkflowSetRepo => _WorkflowSetRepo ?? new WorkflowSetRepo(_dbcontext);
        public IWorkflowTemplateElementRepo WorkflowTemplateElementRepo => _WorkflowTemplateElementRepo ?? new WorkflowTemplateElementRepo(_dbcontext);
        public IWorkflowTemplateElementPropertiesRepo WorkflowTemplateElementPropertiesRepo => _WorkflowTemplateElementPropertiesRepo ?? new WorkflowTemplateElementPropertiesRepo(_dbcontext);
        public IWorkflowTemplateConfigRepo WorkflowTemplateConfigRepo => _workflowTemplateConfigRepo ?? new WorkflowTemplateConfigRepo(_dbcontext);

        #endregion
    }
}
