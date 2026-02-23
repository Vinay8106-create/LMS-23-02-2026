using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationDocumentsConfiguration : BaseEntityConfiguration<LoanApplicationDocuments>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationDocuments> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationDocuments> builder)
        {
            builder.ToTable("LoanApplicationDocuments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DocumentTypeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.EnteredBy)
                   .HasMaxLength(50);
            builder.Property(x => x.EnteredDate)
                   .HasColumnType("datetime")
                   .IsRequired(false);
            builder.Property(x => x.IsMandatory)
                   .HasColumnType("char(1)")
                   .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationDocuments> builder)
        {
            builder.HasOne(x => x.DocumentType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DocumentTypeId, x.DocumentTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }


        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationDocuments> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationDocuments)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.LoanApplicant)
                  .WithMany(ne => ne.LoanApplicationDocuments)
                  .HasForeignKey(fk => fk.LoanApplicantId)
                  .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
