using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationFeesConfiguration : BaseEntityConfiguration<LoanApplicationFees>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationFees> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationFees> builder)
        {
            builder.ToTable("LoanApplicationFees");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FeeAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.IncludeInLoan)
                   .HasColumnType("char(1)")
                   .IsRequired();
            builder.Property(x => x.ReceiptNo)
                   .HasMaxLength(20);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationFees> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationFees)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
