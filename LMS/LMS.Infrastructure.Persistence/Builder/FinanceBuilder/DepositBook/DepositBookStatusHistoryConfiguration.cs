using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookStatusHistoryConfiguration : BaseEntityConfiguration<DepositBookStatusHistory>
    {

        public override void Configure(EntityTypeBuilder<DepositBookStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBookStatusHistory> builder)
        {
            builder.ToTable("DepositBookStatusHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ChangedDate).HasColumnType("datetime");
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChangedBy).HasMaxLength(50).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBookStatusHistory> builder)
        {
            builder.HasOne(re => re.depositBook)
                  .WithMany(ne => ne.depositBookStatusHistories)
                  .HasForeignKey(fk => fk.DepositBookId)
                  .IsRequired(true)
                  .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookStatusHistory> builder)
        {
            builder.HasOne(x => x.status).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);

            builder.HasOne(x => x.ChangedByUser)
                  .WithMany()
                  .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                  .HasForeignKey(x => new { x.ChangedBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
    }
}
