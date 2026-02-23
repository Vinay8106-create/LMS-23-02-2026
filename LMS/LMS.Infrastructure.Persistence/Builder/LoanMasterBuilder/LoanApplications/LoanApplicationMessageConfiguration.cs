using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationMessageConfiguration : BaseEntityConfiguration<LoanApplicationMessage>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationMessage> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationMessage> builder)
        {
            builder.ToTable("LoanApplicationMessage");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Message)
                   .HasMaxLength(1000);
            builder.Property(x => x.IgnoreWarning)
                   .HasColumnType("char(1)")
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationMessage> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationMessages)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
