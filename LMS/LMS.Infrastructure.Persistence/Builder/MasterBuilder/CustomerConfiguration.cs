using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CustomerConfiguration : BaseEntityConfiguration<Customer>
    {
        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<Customer> builder)
        {

            builder.ToTable("Customer");
            builder.Property(c => c.FirstName).HasMaxLength(250);
            builder.Property(c => c.LastName).HasMaxLength(250);
            builder.Property(c => c.ContactNo).HasMaxLength(20);
            builder.Property(c => c.EmailId).HasMaxLength(250);
            builder.Property(c => c.StatusValue).HasMaxLength(5);
            builder.Property(c => c.GenderValue).HasMaxLength(5);
            builder.Property(c => c.MaritalStatusValue).HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Customer> builder)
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

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

        }
    }
}
