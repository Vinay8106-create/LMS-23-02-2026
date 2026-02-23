using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationStatusHistoryConfiguration : BaseEntityConfiguration<LoanApplicationStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationStatusHistory> builder)
        {
            builder.ToTable("LoanApplicationStatusHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.StatusValue)
                   .HasMaxLength(5);
            builder.Property(x => x.ChangedBy)
                   .HasMaxLength(50);
            builder.Property(x => x.ChangedDate)
                   .HasColumnType("datetime")
                   .IsRequired();
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationStatusHistory> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationStatusHistory> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationStatusHistories)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
