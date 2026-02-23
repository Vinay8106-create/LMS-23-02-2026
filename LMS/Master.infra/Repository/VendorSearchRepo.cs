using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;
using Master.Application;
using Master.Domain;

namespace Master.Infra
{
    public class VendorSearchRepo : BaseSearchRepo<Vendor, VendorSearch, VendorSearchResults, VendorSearchCombined>, IVendorSearchRepo
    {
        private readonly LmsDbContext _dbContext;
        public VendorSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public override IQueryable<VendorSearchCombined> BuildInitialQuery(IQueryable<Vendor> queryable)
        {
            var baseQuery = from vendorView in _dbContext.VendorSearch
                            select new VendorSearchCombined
                            {
                                VendorViewModel = vendorView
                            };

            return baseQuery;
        }

        protected override IQueryable<VendorSearchResults> ProjectResults(IQueryable<VendorSearchCombined> query)
        {
            return query.Select(x => new VendorSearchResults
            {
                VendorId = x.VendorViewModel.VendorId,
                VendorRefNo = x.VendorViewModel.VendorRefNo,
                VendorName = x.VendorViewModel.VendorName ?? "-",
                ContactNo = x.VendorViewModel.ContactNo ?? "-",
                EmailId = x.VendorViewModel.EmailId ?? "-",
                TinNumber = x.VendorViewModel.TinNumber ?? "-",
                WebSite = x.VendorViewModel.WebSite ?? "-",
                Status = x.VendorViewModel.Status ?? "-",
                VendorType = x.VendorViewModel.VendorType ?? "-",
                VendorSubType = x.VendorViewModel.VendorSubType ?? "-",
            });
        }
    }
}