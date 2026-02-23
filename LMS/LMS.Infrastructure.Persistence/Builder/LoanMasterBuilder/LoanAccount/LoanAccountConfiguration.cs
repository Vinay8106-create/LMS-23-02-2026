using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistenc
{
    public class LoanAccountConfiguration : BaseEntityConfiguration<LoanAccount>
    {
        public override void Configure(EntityTypeBuilder<LoanAccount> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanAccount> builder)
        {

            builder.ToTable("LoanAccount");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LoanAccountNo)
                   .HasMaxLength(20);

            builder.Property(x => x.LoanAmount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.PrincipalAmount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.InterestAmount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.DisbursedAmount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.LoanStartDate)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.Property(x => x.LoanEndDate)
                   .HasColumnType("datetime2")
                   .IsRequired(false);

            builder.Property(x => x.EMI)
                   .HasPrecision(18, 2);

            builder.Property(x => x.PrincipalPaid)
                   .HasPrecision(18, 2);

            builder.Property(x => x.InterestPaid)
                   .HasPrecision(18, 2);

            builder.Property(x => x.MoratoriumPeriodInMonths);

            builder.Property(x => x.InterestPercentage)
                   .HasPrecision(18, 2);

            builder.Property(x => x.PenaltyAmount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.PenaltyPaid)
                    .HasPrecision(18, 2);

            builder.Property(x => x.FirstRepaymentDate)
                   .HasColumnType("datetime2")
                   .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanAccount> builder)
        {
            builder.HasOne(x => x.LoanStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanStatusId, x.LoanStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanAccount> builder)
        {
            builder.HasOne(x => x.Customer)
                   .WithMany()
                   .HasForeignKey(x => x.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired();
        }
    }
}