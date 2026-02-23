using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanApplicationSearchRepo : BaseSearchRepo<LoanApplication, LoanApplicationSearch, LoanApplicationSearchResults, LoanApplicationSearchCombined>, ILoanApplicationSearchRepo
    {
        protected readonly LmsDbContext _context;
        public LoanApplicationSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<LoanApplicationSearchCombined> BuildInitialQuery(IQueryable<LoanApplication> queryable)
        {
            var baseQuery = from LoanApplicationView in _context.LoanApplicationSearch
                            select new LoanApplicationSearchCombined
                            {
                                LoanApplicationViewModel = LoanApplicationView
                            };

            return baseQuery;
        }

        protected override IQueryable<LoanApplicationSearchResults> ProjectResults(IQueryable<LoanApplicationSearchCombined> query)
        {
            return query.Select(x => new LoanApplicationSearchResults
            {
                LoanApplicationId = x.LoanApplicationViewModel.LoanApplicationId,
                LoanApplicationNo = x.LoanApplicationViewModel.LoanApplicationNo,
                PrimaryApplicantName = x.LoanApplicationViewModel.PrimaryApplicantName ?? "-",
                StudentName = x.LoanApplicationViewModel.StudentName ?? "-",
                LoanApplicationCategoryValue = x.LoanApplicationViewModel.LoanApplicationCategoryValue ?? "-",
                Category = x.LoanApplicationViewModel.Category ?? "-",
                ApplicationTypeValue = x.LoanApplicationViewModel.ApplicationTypeValue ?? "-",
                ApplicationType = x.LoanApplicationViewModel.ApplicationType ?? "-",
                ApplicationSubTypeValue = x.LoanApplicationViewModel.ApplicationSubTypeValue ?? "-",
                ApplicationSubType = x.LoanApplicationViewModel.ApplicationSubType,
                LoanTypeValue = x.LoanApplicationViewModel.LoanTypeValue ?? "-",
                LoanType = x.LoanApplicationViewModel.LoanType,
                ReceivedDate = x.LoanApplicationViewModel.ReceivedDate,
                TotalLoanAmount = x.LoanApplicationViewModel.TotalLoanAmount,
                ApplicationStatusValue = x.LoanApplicationViewModel.ApplicationStatusValue ?? "_",
                Status = x.LoanApplicationViewModel.Status ?? "-",
            });
        }
    }
}
