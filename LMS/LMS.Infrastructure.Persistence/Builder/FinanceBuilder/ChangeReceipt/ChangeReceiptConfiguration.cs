using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptConfiguration : BaseEntityConfiguration<ChangeReceipt>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceipt> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceipt> builder)
        {
            builder.ToTable("ChangeReceipt");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ChangeReceiptRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.OriginalReceiptTransactionNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChangeReceiptStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReceiptReceivedFrom).HasMaxLength(250).IsUnicode(false);
            builder.Property(e => e.ReceiptDate).HasColumnType("date");
            builder.Property(e => e.ReceiptReceivedDate).HasColumnType("date");
            builder.Property(e => e.TotalReceiptAmount).HasPrecision(18, 2);
            builder.Property(e => e.ReceiptCurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.Narration).IsUnicode(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeReceipt> builder)
        {
            builder.HasOne(e => e.ChangeReceiptStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(e => new { e.ChangeReceiptStatusId, e.ChangeReceiptStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(e => e.ReceiptCurrency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(e => new { e.ReceiptCurrencyId, e.ReceiptCurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
