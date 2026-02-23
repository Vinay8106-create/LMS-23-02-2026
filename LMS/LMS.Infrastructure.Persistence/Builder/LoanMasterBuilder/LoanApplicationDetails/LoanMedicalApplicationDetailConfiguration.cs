using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMedicalApplicationDetailConfiguration : BaseEntityConfiguration<LoanMedicalApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanMedicalApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMedicalApplicationDetail> builder)
        {
            builder.ToTable("LoanMedicalApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PatientFirstName).HasMaxLength(50);
            builder.Property(x => x.PatientMiddleName).HasMaxLength(50);
            builder.Property(x => x.PatientLastName).HasMaxLength(50);
            builder.Property(x => x.DateOfBirth).HasColumnType("datetime");
            builder.Property(x => x.BirthRegNo).HasMaxLength(20);
            builder.Property(x => x.NationalId).HasMaxLength(20);
            builder.Property(x => x.PassportNo).HasMaxLength(20);
            builder.Property(x => x.ApplicantRelationshipValue).HasMaxLength(5);
            builder.Property(x => x.MedicalInstituteValue).HasMaxLength(5);
            builder.Property(x => x.LoanPurposeTypeValue).HasMaxLength(5);
            builder.Property(x => x.PreOperationCost).HasPrecision(18, 2);
            builder.Property(x => x.OperationCost).HasPrecision(18, 2);
            builder.Property(x => x.PostOperationCost).HasPrecision(18, 2);
            builder.Property(x => x.TravelCost).HasPrecision(18, 2);
            builder.Property(x => x.IncidentalCost).HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMedicalApplicationDetail> builder)
        {
            builder.HasOne(x => x.ApplicantRelationship)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicantRelationshipId, x.ApplicantRelationshipValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.MedicalInstitute)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.MedicalInstituteId, x.MedicalInstituteValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanPurpose)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanPurposeTypeId, x.LoanPurposeTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMedicalApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanMedicalApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
