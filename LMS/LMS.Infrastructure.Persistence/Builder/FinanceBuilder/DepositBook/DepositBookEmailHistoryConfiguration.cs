using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookEmailHistoryConfiguration : BaseEntityConfiguration<DepositBookEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<DepositBookEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBookEmailHistory> builder)
        {
            builder.ToTable("DepositBookEmailHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.SentDate).HasColumnType("datetime");
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.SentBy).HasMaxLength(50).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBookEmailHistory> builder)
        {
            builder.HasOne(re => re.depositBook)
                  .WithMany(ne => ne.depositBookEmailHistories)
                  .HasForeignKey(fk => fk.DepositBookId)
                  .IsRequired(true)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SendUser)
                  .WithMany()
                  .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                  .HasForeignKey(x => new { x.SentBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookEmailHistory> builder)
        {
            builder.HasOne(x => x.status).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);
        }
    }
}
