using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationIncomeDocumentsConfiguration : BaseEntityConfiguration<LoanApplicationIncomeDocuments>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationIncomeDocuments> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationIncomeDocuments> builder)
        {
            builder.ToTable("LoanApplicationIncomeDocuments");
            builder.HasKey(x => x.Id);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationIncomeDocuments> builder)
        {
            builder.HasOne(re => re.LoanApplicationIncomeDetails)
                   .WithMany(ne => ne.LoanApplicationIncomeDocuments)
                   .HasForeignKey(fk => fk.LoanApplicationIncomeDetailsId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
