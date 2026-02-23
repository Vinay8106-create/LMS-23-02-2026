using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ReceiptConfiguration : BaseEntityConfiguration<Receipt>
    {
        public override void Configure(EntityTypeBuilder<Receipt> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable("Receipt");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ReceiptRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ReceiptStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReceivedFrom).HasMaxLength(250).IsUnicode(false);
            builder.Property(e => e.ReceiptDate).HasColumnType("date");
            builder.Property(e => e.ReceivedDate).HasColumnType("date");
            builder.Property(e => e.TotalReceiptAmount).HasPrecision(18, 2);
            builder.Property(e => e.ReceiptCurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.Narration).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasMany(re => re.ReceiptDetails)
                   .WithOne(ne => ne.Receipt)
                   .HasForeignKey(fk => fk.ReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.Remittances)
                   .WithOne(ne => ne.Receipt)
                   .HasForeignKey(fk => fk.ReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasOne(x => x.ReceiptStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceiptStatusId, x.ReceiptStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ReceiptCurrency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceiptCurrencyId, x.ReceiptCurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
