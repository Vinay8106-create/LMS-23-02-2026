using Finance.Domain;
using Galaxy.Domain.Models;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterAssignedCashierHistoryConfiguration : BaseEntityConfiguration<CashCounterAssignedCashierHistory>
    {
        public override void Configure(EntityTypeBuilder<CashCounterAssignedCashierHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterAssignedCashierHistory> builder)
        {
            builder.ToTable("CashCounterAssignedCashierHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AssignedTo).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.StartDate).HasColumnType("datetime");
            builder.Property(x => x.EndDate).HasColumnType("datetime");
            builder.Property(x => x.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.Notes).IsUnicode(false);
            builder.Property(x => x.ChangedBy).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.ChangedDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterAssignedCashierHistory> builder)
        {
            builder.HasOne(x => x.CashCounterAssignedCashier)
                   .WithMany(x => x.CashCounterAssignedCashierHistories)
                   .HasForeignKey(x => x.CashCounterAssignedCashierId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CashCounterAssignedCashierHistory> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedToFullName)
                   .WithOne()
                   .HasPrincipalKey<User>(Usr => new { Usr.UserLoginId })
                   .HasForeignKey<CashCounterAssignedCashierHistory>(x => new { x.AssignedTo })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
