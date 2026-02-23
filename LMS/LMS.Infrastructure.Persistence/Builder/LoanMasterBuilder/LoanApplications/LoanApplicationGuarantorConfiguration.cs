using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationGuarantorConfiguration : BaseEntityConfiguration<LoanApplicationGuarantor>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationGuarantor> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationGuarantor> builder)
        {
            builder.ToTable("LoanApplicationGuarantor");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.GuarantorName)
                   .HasMaxLength(500);
            builder.Property(x => x.DateOfBirth)
                   .HasColumnType("datetime")
                   .IsRequired();
            builder.Property(x => x.BirthRegNo)
                   .HasMaxLength(20);
            builder.Property(x => x.NationalIdNo)
                   .HasMaxLength(20);
            builder.Property(x => x.PassportNo)
                   .HasMaxLength(20);
            builder.Property(x => x.ApplicantRelationshipValue)
                   .HasMaxLength(5);
            builder.Property(x => x.EmailId)
                   .HasMaxLength(500);
            builder.Property(x => x.ContactNo)
                   .HasMaxLength(20);
            builder.Property(x => x.NetWorth)
                   .HasPrecision(18, 2);
            builder.Property(x => x.OtherRelationshipDescription)
                   .HasMaxLength(1000);
            builder.Property(x => x.GuaranteedAmount)
                   .HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationGuarantor> builder)
        {
            builder.HasOne(x => x.ApplicationRelationship)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ApplicantRelationshipId, x.ApplicantRelationshipValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationGuarantor> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationGuarantors)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
