using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestDetailConfiguration : BaseEntityConfiguration<PenaltyWaiverRequestDetail>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequestDetail> builder)
        {
            ConfigureModelProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequestDetail> builder)
        {
            builder.ToTable("PenaltyWaiverRequestDetail");

            builder.Property(e => e.PenaltyWaiverRequestId).IsRequired();
            builder.Property(e => e.InsurancePolicyId).IsRequired();
            builder.Property(e => e.OutstandingPenaltyAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(e => e.RequestedWaiverAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(e => e.ApprovedWaiverAmount).HasPrecision(18, 2).IsRequired();
        }
    }
}
