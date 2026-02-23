using Galaxy.Domain.Models;

namespace LoanMasterModule.Domain {
    public class LoanApplicationEmailHistory : BaseEntity {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public long CommunicationTrackingId { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
    }
}
