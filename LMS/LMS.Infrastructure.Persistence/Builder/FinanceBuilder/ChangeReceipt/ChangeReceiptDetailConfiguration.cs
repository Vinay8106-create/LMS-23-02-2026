using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptDetailConfiguration : BaseEntityConfiguration<ChangeReceiptDetail>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceiptDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceiptDetail> builder)
        {
            builder.ToTable("ChangeReceiptDetail");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ReceiptModeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BankName).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.LocationValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BankBranchCode).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChequeNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.TransactionNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.CardTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReceiptDetailStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChequeDate).HasColumnType("date");
            builder.Property(e => e.ReceiptAmount).HasPrecision(18, 2);
            builder.Property(e => e.ChequeBounceCharge).HasPrecision(18, 2);
            builder.Property(e => e.ReceivedAmount).HasPrecision(18, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeReceiptDetail> builder)
        {
            builder.HasOne(d => d.ChangeReceipt)
                   .WithMany(p => p.ChangeReceiptDetails)
                   .HasForeignKey(d => d.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeReceiptDetail> builder)
        {
            builder.HasOne(d => d.ReceiptDetailStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(d => new { d.ReceiptDetailStatusId, d.ReceiptDetailStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(d => d.ReceiptMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(d => new { d.ReceiptModeId, d.ReceiptModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(d => d.Location)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(d => new { d.LocationId, d.LocationValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(d => d.CardType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(d => new { d.CardTypeId, d.CardTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
