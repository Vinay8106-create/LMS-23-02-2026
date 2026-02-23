using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationEmailHistoryConfiguration : BaseEntityConfiguration<LoanApplicationEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationEmailHistory> builder)
        {
            builder.ToTable("LoanApplicationEmailHistory");
            builder.HasKey(x => x.Id);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationEmailHistory> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationEmailHistories)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
