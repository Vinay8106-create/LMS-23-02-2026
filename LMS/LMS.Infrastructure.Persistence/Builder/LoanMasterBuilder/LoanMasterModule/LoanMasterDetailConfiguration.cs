using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDetailConfiguration : BaseEntityConfiguration<LoanMasterDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDetail> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("LoanMasterDetail");
            builder.Property(l => l.LoanApplicationTypeValue).HasMaxLength(5).IsUnicode(false);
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
            builder.Property(l => l.LoanApplicationSubTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.IsHoldInterest).HasMaxLength(1).IsUnicode(false);
            builder.Property(l => l.MemberTypeValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDetail> builder)
        {
            builder.HasOne(x => x.LoanApplicationType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanApplicationTypeId, x.LoanApplicationTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanApplicationSubType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanApplicationSubTypeId, x.LoanApplicationSubTypeValue })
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

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDetail> builder)
        {
            builder.HasOne(re => re.LoanMaster)
                   .WithMany(ne => ne.LoanMasterDetails)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
