using Finance.Domain;
using Finance.Interfaces;
using Galaxy.Infra;
using LMS.Persistence;

namespace Finance.Infra
{
    public class RefundRequestPaymentRepo : Repository<RefundRequestPayment>, IRefundRequestPaymentRepo
    {
        private readonly LmsDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        public RefundRequestPaymentRepo(LmsDbContext context, IServiceProvider serviceProvider) : base(context)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }
    }
}
