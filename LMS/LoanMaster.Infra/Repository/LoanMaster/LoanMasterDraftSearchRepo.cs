using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;
using LoanMasterModule.Application;
using LoanMasterModule.Domain;

namespace LoanMasterModule.Infra
{
    public class LoanMasterDraftSearchRepo : BaseSearchRepo<LoanMasterDraft, LoanMasterDraftSearch, LoanMasterDraftSearchResults, LoanMasterDraftSearchCombined>, ILoanMasterDraftSearchRepo
    {
        protected readonly LmsDbContext _context;
        public LoanMasterDraftSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public override IQueryable<LoanMasterDraftSearchCombined> BuildInitialQuery(IQueryable<LoanMasterDraft> queryable)
        {
            var baseQuery = from LoadMasterDraftView in _context.LoanMasterDraftSearch
                            select new LoanMasterDraftSearchCombined
                            {
                                ViewModel = LoadMasterDraftView
                            };

            return baseQuery;
        }

        protected override IQueryable<LoanMasterDraftSearchResults> ProjectResults(IQueryable<LoanMasterDraftSearchCombined> query)
        {
            return query.Select(x => new LoanMasterDraftSearchResults
            {
                Id = x.ViewModel.Id,
                LoanTypeValue = x.ViewModel.LoanTypeValue ?? "-",
                LoanType = x.ViewModel.LoanType ?? "-",
                LoanApplicationTypeValue = x.ViewModel.LoanApplicationTypeValue ?? "-",
                LoanApplicationType = x.ViewModel.LoanApplicationType ?? "-",
                LoanCode = x.ViewModel.LoanCode ?? "-",
                EffectiveDate = x.ViewModel.EffectiveDate,
                DraftStatusValue = x.ViewModel.DraftStatusValue,
                DraftStatus = x.ViewModel.DraftStatus ?? "-",
                StatusValue = x.ViewModel.StatusValue ?? "-",
                Status = x.ViewModel.Status ?? "-",
            });
        }
    }
}
