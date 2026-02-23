using Finance.Domain;
using Galaxy.Domain.Models;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterAssignedCashierConfiguration : BaseEntityConfiguration<CashCounterAssignedCashier>
    {
        public override void Configure(EntityTypeBuilder<CashCounterAssignedCashier> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterAssignedCashier> builder)
        {
            builder.ToTable("CashCounterAssignedCashier");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AssignedTo).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.StartDate).HasColumnType("datetime");
            builder.Property(x => x.EndDate).HasColumnType("datetime");
            builder.Property(x => x.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.Notes).HasMaxLength(2500).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterAssignedCashier> builder)
        {
            builder.HasOne(x => x.CashCounter)
                   .WithMany(x => x.CashCounterAssignedCashiers)
                   .HasForeignKey(x => x.CashCounterId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CashCounterAssignedCashier> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedToUser)
                   .WithOne()
                   .HasPrincipalKey<User>(Usr => new { Usr.UserLoginId })
                   .HasForeignKey<CashCounterAssignedCashier>(x => new { x.AssignedTo })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
