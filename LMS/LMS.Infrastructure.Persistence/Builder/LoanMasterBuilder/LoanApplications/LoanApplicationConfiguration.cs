using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationConfiguration : BaseEntityConfiguration<LoanApplication>
    {
        public override void Configure(EntityTypeBuilder<LoanApplication> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplication> builder)
        {
            builder.ToTable("LoanApplication");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanCode).HasMaxLength(10);
            builder.Property(x => x.ApplicationTypeValue).HasMaxLength(5);
            builder.Property(x => x.ApplicationStatusValue).HasMaxLength(5);
            builder.Property(x => x.ReceivedBy).HasMaxLength(50);
            builder.Property(x => x.ReceivedDate).HasColumnType("datetime").IsRequired();
            builder.Property(x => x.AppliedBy).HasMaxLength(100);
            builder.Property(x => x.AppliedDate).HasColumnType("datetime").IsRequired();
            builder.Property(x => x.EnteredBy).HasMaxLength(50);
            builder.Property(x => x.EnteredDate).HasColumnType("datetime").IsRequired();
            builder.Property(x => x.ApprovedBy).HasMaxLength(50);
            builder.Property(x => x.ApprovedDate).HasColumnType("datetime").IsRequired(false);
            builder.Property(x => x.DisbursedBy).HasMaxLength(50);
            builder.Property(x => x.DisbursedDate).HasColumnType("datetime").IsRequired(false);
            builder.Property(x => x.RequestedAmount).HasPrecision(18, 2);
            builder.Property(x => x.RecommendedAmount).HasPrecision(18, 2);
            builder.Property(x => x.ApprovedAmount).HasPrecision(18, 2);
            builder.Property(x => x.DisbursedAmount).HasPrecision(18, 2);
            builder.Property(x => x.PreferredMonthlyPremiumAmount).HasPrecision(18, 2);
            builder.Property(x => x.AmountInHand).HasPrecision(18, 2);
            builder.Property(x => x.AmountInBank).HasPrecision(18, 2);
            builder.Property(x => x.OtherAvailableSource).HasPrecision(18, 2);
            builder.Property(x => x.TotalSourceCost).HasPrecision(18, 2);
            builder.Property(x => x.TotalAmountPaid).HasPrecision(18, 2);
            builder.Property(x => x.MovableAssetValue).HasPrecision(18, 2);
            builder.Property(x => x.ImMovableAssetValue).HasPrecision(18, 2);
            builder.Property(x => x.CurrentLiabilityValue).HasPrecision(18, 2);
            builder.Property(x => x.LoanApplicationCategoryValue).HasMaxLength(5);
            builder.Property(x => x.ReceivedModeValue).HasMaxLength(5);
            builder.Property(x => x.InterestRate).HasPrecision(5, 2);
            builder.Property(x => x.InterestCalculationTypeValue).HasMaxLength(5);
            builder.Property(x => x.LoanApplicationNo).HasMaxLength(20);
            builder.Property(x => x.TotalLoanAmount).HasPrecision(18, 2);
            builder.Property(x => x.PreClosurePaidDate).HasColumnType("datetime").IsRequired(false);
            builder.Property(x => x.ApplicationSubTypeValue).HasMaxLength(5);
            builder.Property(x => x.MemberTypeValue).HasMaxLength(5);
            builder.Property(x => x.PrimaryApplicantName).HasMaxLength(500);
            builder.Property(x => x.ReviewedOfficerId).HasMaxLength(50);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplication> builder)
        {
            builder.HasOne(x => x.ApplicationType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicationTypeId, x.ApplicationTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ApplicationStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicationStatusId, x.ApplicationStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanApplicationCategory)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanApplicationCategoryId, x.LoanApplicationCategoryValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ReceivedMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceivedModeId, x.ReceivedModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.InterestCalculationType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.InterestCalculationTypeId, x.InterestCalculationTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.ApplicationSubType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicationSubTypeId, x.ApplicationSubTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.MemberType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.MemberTypeId, x.MemberTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplication> builder)
        {
            builder.HasOne(re => re.LoanMaster)
                   .WithMany(ne => ne.LoanApplications)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}