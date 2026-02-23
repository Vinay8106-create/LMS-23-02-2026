using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookConfiguration : BaseEntityConfiguration<DepositBook>
    {
        public override void Configure(EntityTypeBuilder<DepositBook> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBook> builder)
        {
            builder.ToTable("DepositBook");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DepositBookNo).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.EffectiveDate).HasColumnType("datetime");
            builder.Property(e => e.OpenTime).HasColumnType("datetime");
            builder.Property(e => e.CloseTime).HasColumnType("datetime");
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReconciledBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.ReconciledDate).HasColumnType("datetime");
            builder.Property(e => e.CashCounterId);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBook> builder)
        {
            builder.HasOne(re => re.CashCounter)
                   .WithMany(ne => ne.depositBooks)
                   .HasForeignKey(fk => fk.CashCounterId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(re => re.cashCounterAssignedCashier)
                   .WithMany(ne => ne.DepositBooks)
                   .HasForeignKey(fk => fk.CashCounterAssignedCashierId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookEmailHistories)
                   .WithOne(ne => ne.depositBook)
                   .HasForeignKey(fk => fk.DepositBookId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookNotess)
                   .WithOne(ne => ne.depositBook)
                   .HasForeignKey(fk => fk.DepositBookId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookStatusHistories)
                   .WithOne(ne => ne.depositBook)
                   .HasForeignKey(fk => fk.DepositBookId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookSummaries)
                   .WithOne(ne => ne.depositBook)
                   .HasForeignKey(fk => fk.DepositBookId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBook> builder)
        {
            builder.HasOne(x => x.Status).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);

            builder.HasOne(x => x.ReconciledByUser)
                  .WithMany()
                  .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                  .HasForeignKey(x => new { x.ReconciledBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
    }
}
