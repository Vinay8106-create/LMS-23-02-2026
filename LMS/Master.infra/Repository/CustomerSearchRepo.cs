using Galaxy.Infra.Repository;
using LMS.Dto;
using LMS.Persistence;
using Master.Application;
using Master.Domain;

namespace Master.Infra
{
    public class CustomerSearchRepo : BaseSearchRepo<Customer, CustomerSearch, CustomerSearchResults, CustomerSearchCombined>, ICustomerSearchRepo
    {
        private readonly LmsDbContext _dbContext;
        public CustomerSearchRepo(LmsDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public override IQueryable<CustomerSearchCombined> BuildInitialQuery(IQueryable<Customer> queryable)
        {
            var baseQuery = from customerView in _dbContext.CustomerSearch
                            select new CustomerSearchCombined
                            {
                                CustomerViewModel = customerView
                            };

            return baseQuery;
        }

        protected override IQueryable<CustomerSearchResults> ProjectResults(IQueryable<CustomerSearchCombined> query)
        {
            return query.Select(x => new CustomerSearchResults
            {
                CustomerId = x.CustomerViewModel.CustomerId,
                CustomerRefNo = x.CustomerViewModel.CustomerRefNo,
                CustomerName = x.CustomerViewModel.CustomerName ?? "-",
                ContactNo = x.CustomerViewModel.ContactNo ?? "-",
                EmailId = x.CustomerViewModel.EmailId ?? "-",
                Status = x.CustomerViewModel.Status ?? "-",
            });
        }
    }
}
