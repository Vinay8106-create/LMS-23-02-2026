using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CreditMemoStatusHistoryConfiguration : BaseEntityConfiguration<CreditMemoStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<CreditMemoStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<CreditMemoStatusHistory> builder)
        {
            builder.ToTable("CreditMemoStatusHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ChangedBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.CreditMemoStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChangedDate).HasColumnType("datetime");
            builder.Property(e => e.TatInHours).HasPrecision(18, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CreditMemoStatusHistory> builder)
        {
            builder.HasOne(re => re.CreditMemo)
                   .WithMany(ne => ne.CreditMemoStatusHistories)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CreditMemoStatusHistory> builder)
        {
            builder.HasOne(x => x.CreditMemoStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CreditMemoStatusId, x.CreditMemoStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ChangedUser)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.UserLoginId })
                  .HasForeignKey(x => new { x.ChangedBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.ChangedUser)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.UserLoginId })
                  .HasForeignKey(x => new { x.ChangedBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
    }
}

