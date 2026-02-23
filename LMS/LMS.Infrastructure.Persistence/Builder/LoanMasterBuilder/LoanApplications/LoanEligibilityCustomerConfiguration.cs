using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanEligibilityCustomerConfiguration : BaseEntityConfiguration<LoanEligibilityCustomer>
    {
        public override void Configure(EntityTypeBuilder<LoanEligibilityCustomer> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanEligibilityCustomer> builder)
        {
            builder.ToTable("LoanEligibilityCustomer");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FirstName)
                   .HasMaxLength(100)
                   .IsUnicode(true);
            builder.Property(x => x.MiddleName)
                   .HasMaxLength(100)
                   .IsUnicode(true);
            builder.Property(x => x.LastName)
                   .HasMaxLength(100)
                   .IsUnicode(true);
            builder.Property(x => x.EmailId)
                    .HasMaxLength(100)
                    .IsUnicode(true);
            builder.Property(x => x.ContactNo)
                   .HasMaxLength(10);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanEligibilityCustomer> builder)
        {
            builder.HasMany(re => re.LoanEligibilityChecks)
                   .WithOne(ne => ne.LoanEligibilityCustomer)
                   .HasForeignKey(fk => fk.LoanEligibilityCustomerId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
