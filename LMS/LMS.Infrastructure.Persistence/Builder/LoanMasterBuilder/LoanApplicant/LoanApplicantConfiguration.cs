using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicantConfiguration : BaseEntityConfiguration<LoanApplicant>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicant> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicant> builder)
        {

            builder.ToTable("LoanApplicant");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FirstName)

                   .HasMaxLength(250)

                   .IsUnicode(true);

            builder.Property(x => x.MiddleName)

                   .HasMaxLength(250)

                   .IsUnicode(true);

            builder.Property(x => x.LastName)

                   .HasMaxLength(250)

                   .IsUnicode(true);

            builder.Property(x => x.BirthRegNo)

                   .HasMaxLength(20);

            builder.Property(x => x.Tin)

                   .HasMaxLength(20);

            builder.Property(x => x.NationalIdNo)

                   .HasMaxLength(20);

            builder.Property(x => x.PassportNo)

                   .HasMaxLength(20);

            builder.Property(x => x.DateOfBirth)

                   .HasColumnType("datetime2")

                   .IsRequired(false);

            builder.Property(x => x.GenderValue)

                   .HasMaxLength(5);

            builder.Property(x => x.MaritalStatusValue)

                   .HasMaxLength(5);

            builder.Property(x => x.ContactNo)

                   .HasMaxLength(20);

            builder.Property(x => x.AlternateContactNo)

                   .HasMaxLength(20);

            builder.Property(x => x.EmailId)

                   .HasMaxLength(500);

            builder.Property(x => x.FatherName)

                   .HasMaxLength(500);

            builder.Property(x => x.MotherName)

                   .HasMaxLength(500);

            builder.Property(x => x.SpouseName)

                   .HasMaxLength(500);

            builder.Property(x => x.CurrentResidenceValue)

                   .HasMaxLength(5);

            builder.Property(x => x.CustomerRefNo)

                    .HasMaxLength(20);

            builder.Property(x => x.IsPrimaryApplicant)

                   .HasColumnType("char(1)")

                   .IsRequired();

            builder.Property(x => x.RequestedAmount)

                    .HasPrecision(18, 2);

            builder.Property(x => x.RecommendedAmount)

                    .HasPrecision(18, 2);

            builder.Property(x => x.ApprovedAmount)

                    .HasMaxLength(1);

            builder.Property(x => x.DisbursedAmount)

                    .HasMaxLength(1);

            builder.Property(x => x.ApplicantAdd)

                   .HasColumnType("char(1)")

                   .IsRequired(false);

            builder.Property(x => x.ApplicantRemove)

                   .HasColumnType("char(1)")

                   .IsRequired(false);

            builder.Property(x => x.OldOrNew)

                   .HasColumnType("char(1)")

                   .IsRequired(false);

            builder.Property(x => x.IsSecureLoan)

                   .HasColumnType("char(1)")

                   .IsRequired(false);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicant> builder)

        {

            builder.HasOne(x => x.Gender)

                   .WithMany()

                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                   .HasForeignKey(x => new { x.GenderId, x.GenderValue })

                   .OnDelete(DeleteBehavior.NoAction)

                   .IsRequired(false);

            builder.HasOne(x => x.MaritalStatus)

                   .WithMany()

                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                   .HasForeignKey(x => new { x.MaritalStatusId, x.MaritalStatusValue })

                   .OnDelete(DeleteBehavior.NoAction)

                   .IsRequired(false);

            builder.HasOne(x => x.CurrentResidence)

                   .WithMany()

                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                   .HasForeignKey(x => new { x.CurrentResidenceId, x.CurrentResidenceValue })

                   .OnDelete(DeleteBehavior.NoAction)

                   .IsRequired(false);

        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicant> builder)
        {

            builder.HasOne(x => x.LoanApplication)

                   .WithMany(x => x.LoanApplicants)

                   .HasForeignKey(x => x.LoanApplicationId)

                   .OnDelete(DeleteBehavior.Cascade);

        }


    }

}

