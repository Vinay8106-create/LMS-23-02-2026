using Galaxy.Domain.Models;
using LMS.Constants;

namespace LoanMasterModule.Domain
{
    public class LoanPersonalApplicationDetail : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public int RequiredForId { get; set; } = LoanApplicationConstants.LoanApplicationConst.ApplicantRelationshipId;
        public string RequiredForValue { get; set; }
        public virtual ConfigValue? RequiredFor { get; set; }
        public int PurposeTypeId { get; set; } = LoanApplicationConstants.LoanPersonalApplicationDetail.PurposeTypeId;
        public string PurposeTypeValue { get; set; }
        public virtual ConfigValue? Purpose { get; set; }
        public decimal RequiredAmount { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
    }
}