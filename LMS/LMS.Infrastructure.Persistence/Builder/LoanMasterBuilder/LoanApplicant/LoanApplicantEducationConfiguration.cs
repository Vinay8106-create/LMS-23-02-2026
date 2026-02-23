using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicantEducationConfiguration : BaseEntityConfiguration<LoanApplicantEducation>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicantEducation> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicantEducation> builder)
        {
            builder.ToTable("LoanApplicantEducation");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CourseName)
                   .HasMaxLength(500);
            builder.Property(x => x.DegreeName)
                   .HasMaxLength(500);
            builder.Property(x => x.UniversitySchoolName)
                   .HasMaxLength(500);
            builder.Property(x => x.Grade)
                   .HasMaxLength(500);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicantEducation> builder)
        {
            builder.HasOne(x => x.LoanApplicant)
                   .WithMany(x => x.LoanApplicantEducations)
                   .HasForeignKey(x => x.LoanApplicantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}