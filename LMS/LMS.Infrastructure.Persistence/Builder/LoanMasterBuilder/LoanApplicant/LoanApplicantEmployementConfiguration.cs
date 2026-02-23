using Galaxy.Infra.EntityConfig;

using LoanMasterModule.Domain;

using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{

    public class LoanApplicantEmploymentConfiguration : BaseEntityConfiguration<LoanApplicantEmployment>
    {

        public override void Configure(EntityTypeBuilder<LoanApplicantEmployment> builder)
        {

            ConfigureModelProperties(builder);

            ConfigureModelDescriptionProperties(builder);

            ConfigureModelRelationships(builder);

            base.Configure(builder);

        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicantEmployment> builder)
        {

            builder.ToTable("LoanApplicantEmployment");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmployerRefNo).HasMaxLength(500);

            builder.Property(x => x.EmployerName).HasMaxLength(500);

            builder.Property(x => x.OccupationValue).HasMaxLength(500);

            builder.Property(x => x.EmployeeNo).HasMaxLength(500);

            builder.Property(x => x.StartDate).HasColumnType("datetime2").IsRequired();

            builder.Property(x => x.EndDate).HasColumnType("datetime2").IsRequired(false);

            builder.Property(x => x.SpouseWorking).HasColumnType("char(1)").IsRequired(false);

            builder.Property(x => x.MonthlySalaryIncome).HasPrecision(18, 2);

            builder.Property(x => x.MonthlyOtherIncome).HasPrecision(18, 2);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicantEmployment> builder)

        {

            builder.HasOne(x => x.Occupation)

                   .WithMany()

                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                   .HasForeignKey(x => new { x.OccupationId, x.OccupationValue })

                   .OnDelete(DeleteBehavior.NoAction)

                   .IsRequired(false);

            builder.HasOne(x => x.Designation)

                   .WithMany()

                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                   .HasForeignKey(x => new { x.DesignationId, x.DesignationValue })

                   .OnDelete(DeleteBehavior.NoAction)

                   .IsRequired(false);

        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicantEmployment> builder)
        {

            builder.HasOne(x => x.LoanApplicant)

                   .WithMany(x => x.LoanApplicantEmployments)

                   .HasForeignKey(x => x.LoanApplicantId)

                   .OnDelete(DeleteBehavior.Cascade);

        }

    }

}

