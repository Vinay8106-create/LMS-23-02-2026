using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ReceiptStatusHistoryConfiguration : BaseEntityConfiguration<ReceiptStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<ReceiptStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<ReceiptStatusHistory> builder)
        {
            builder.HasKey(e => e.Id);
            builder.ToTable("ReceiptStatusHistory");

            builder.Property(e => e.ReceiptStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChangedBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.ChangedDate).HasColumnType("datetime");
        }

        public virtual void ConfigureModelRelationships(EntityTypeBuilder<ReceiptStatusHistory> builder)
        {
            builder.HasOne(re => re.Receipt)
                .WithMany(ne => ne.ReceiptStatusHistories)
                .HasForeignKey(fk => fk.ReceiptId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public virtual void ConfigureModelDescriptionProperties(EntityTypeBuilder<ReceiptStatusHistory> builder)
        {
            builder.HasOne(x => x.ReceiptStatus)
                .WithMany()
                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                .HasForeignKey(x => new { x.ReceiptStatusId, x.ReceiptStatusValue })
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);

            builder.HasOne(x => x.ChangedByUserFullName)
               .WithMany()
               .HasPrincipalKey(Usr => new { Usr.UserLoginId })
               .HasForeignKey(x => new { x.ChangedBy })
               .OnDelete(DeleteBehavior.NoAction)
               .IsRequired(false);
        }
    }
}
