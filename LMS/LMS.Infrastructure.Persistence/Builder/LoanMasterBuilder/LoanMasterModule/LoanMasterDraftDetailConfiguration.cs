using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftDetailConfiguration : BaseEntityConfiguration<LoanMasterDraftDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraftDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraftDetail> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("LoanMasterDraftDetail");
            builder.Property(l => l.ApplicationTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.MinInterestRate).HasPrecision(5, 2);
            builder.Property(l => l.MaxInterestRate).HasPrecision(5, 2);
            builder.Property(l => l.FixedInterestRate).HasPrecision(5, 2);
            builder.Property(l => l.MinLoanAmount).HasPrecision(20, 2);
            builder.Property(l => l.MaxLoanAmount).HasPrecision(20, 2);
            builder.Property(l => l.FixedLoanAmount).HasPrecision(20, 2);
            builder.Property(l => l.MoratoriaumPeriodInYear);
            builder.Property(l => l.MoratoriaumPeriodInMonth);
            builder.Property(l => l.MoratoriaumPeriodInDays);
            builder.Property(l => l.InterestCalculationTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.ApplicationSubTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.IsHoldInterest).HasMaxLength(1).IsUnicode(false);
            builder.Property(l => l.MemberTypeValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDraftDetail> builder)
        {
            builder.HasOne(x => x.ApplicationType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicationTypeId, x.ApplicationTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ApplicationSubType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.ApplicationSubTypeId, x.ApplicationSubTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.InterestCalculationType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.InterestCalculationTypeId, x.InterestCalculationTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.MemberType)
                 .WithMany()
                 .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                 .HasForeignKey(x => new { x.MemberTypeId, x.MemberTypeValue })
                 .OnDelete(DeleteBehavior.NoAction)
                 .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraftDetail> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDraftDetails)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
