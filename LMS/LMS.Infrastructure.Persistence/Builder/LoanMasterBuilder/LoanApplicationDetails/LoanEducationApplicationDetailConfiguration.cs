using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanEducationApplicationDetailConfiguration : BaseEntityConfiguration<LoanEducationApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanEducationApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanEducationApplicationDetail> builder)
        {
            builder.ToTable("LoanEducationApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.StudentFirstName).HasMaxLength(50);
            builder.Property(x => x.StudentMiddleName).HasMaxLength(50);
            builder.Property(x => x.StudentLastName).HasMaxLength(50);
            builder.Property(x => x.DateOfBirth).HasColumnType("datetime");
            builder.Property(x => x.BirthRegNo).HasMaxLength(20);
            builder.Property(x => x.NationalIdNo).HasMaxLength(20);
            builder.Property(x => x.PassportNo).HasMaxLength(20);
            builder.Property(x => x.ApplicantRelationshipValue).HasMaxLength(5);
            builder.Property(x => x.EducationalInstitutionValue).HasMaxLength(5);
            builder.Property(x => x.InstituteContactPersonName).HasMaxLength(200);
            builder.Property(x => x.InstituteContactPersonPhoneNo).HasMaxLength(200);
            builder.Property(x => x.InstituteContactPersonEmail).HasMaxLength(200);
            builder.Property(x => x.EducationalInstitutionCourseName).HasMaxLength(100);
            builder.Property(x => x.StartDate).HasColumnType("datetime");
            builder.Property(x => x.EndDate).HasColumnType("datetime");
            builder.Property(x => x.TermFee).HasPrecision(18, 2);
            builder.Property(x => x.AccommodationFee).HasPrecision(18, 2);
            builder.Property(x => x.BookEquipmentFee).HasPrecision(18, 2);
            builder.Property(x => x.TravelExpense).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpense).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpenseDescription).HasMaxLength(250);
            builder.Property(x => x.TermTypeValue).HasMaxLength(5);
            builder.Property(x => x.StudentAllowance).HasPrecision(18, 2);
            builder.Property(x => x.StudentNumber).HasMaxLength(50);
            builder.Property(x => x.StudentContactNumber).HasMaxLength(20);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanEducationApplicationDetail> builder)
        {
            builder.HasOne(x => x.ApplicantRelationship)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicantRelationshipId, x.ApplicantRelationshipValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.EducationalInstitution)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.EducationalInstitutionId, x.EducationalInstitutionValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Term)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.TermTypeId, x.TermTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanEducationApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanEducationApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
