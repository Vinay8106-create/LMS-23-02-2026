using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ReceiptDetailConfiguration : BaseEntityConfiguration<ReceiptDetail>
    {
        public override void Configure(EntityTypeBuilder<ReceiptDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<ReceiptDetail> builder)
        {
            builder.ToTable("ReceiptDetail");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ReceiptModeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReceiptAmount).HasPrecision(18, 2);
            builder.Property(e => e.BankName).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.LocationValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BankBranchCode).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChequeNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChequeDate).HasColumnType("datetime");
            builder.Property(e => e.TransactionNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.CardTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ReceiptDetailStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChequeBounceCharge).HasPrecision(18, 2);
            builder.Property(e => e.ReceivedAmount).HasPrecision(18, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ReceiptDetail> builder)
        {
            builder.HasOne(re => re.Receipt)
                   .WithMany(ne => ne.ReceiptDetails)
                   .HasForeignKey(fk => fk.ReceiptId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ReceiptDetail> builder)
        {
            builder.HasOne(x => x.ReceiptDetailStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceiptDetailStatusId, x.ReceiptDetailStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ReceiptMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceiptModeId, x.ReceiptModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.CardType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CardTypeId, x.CardTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Location)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LocationId, x.LocationValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
