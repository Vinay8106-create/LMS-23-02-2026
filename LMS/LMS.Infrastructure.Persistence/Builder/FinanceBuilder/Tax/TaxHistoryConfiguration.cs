using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class TaxHistoryConfiguration : BaseEntityConfiguration<TaxHistory>
    {
        public override void Configure(EntityTypeBuilder<TaxHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureRelationships(builder);
            ConfigureModelUserFullNameProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<TaxHistory> builder)
        {
            builder.ToTable("TaxHistory");
            builder.Property(e => e.EffectiveDate).HasColumnType("date").IsRequired();
            builder.Property(e => e.TaxPercentage).HasPrecision(5, 2).IsRequired();
            builder.Property(e => e.PreparedBy).HasMaxLength(45).IsUnicode(false).IsRequired();
            builder.Property(e => e.PreparedDate).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.ApprovedBy).HasMaxLength(45).IsUnicode(false).IsRequired();
            builder.Property(e => e.ApprovedDate).HasColumnType("datetime");
        }

        private void ConfigureRelationships(EntityTypeBuilder<TaxHistory> builder)
        {
            builder.HasOne(th => th.Tax)
                   .WithMany(t => t.TaxHistories)
                   .HasForeignKey(th => th.TaxId)
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired();
        }
        public virtual void ConfigureModelUserFullNameProperties(EntityTypeBuilder<TaxHistory> builder)
        {
            builder.HasOne(x => x.PreparedByUser)
                .WithMany()
                .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                .HasForeignKey(x => new { x.PreparedBy })
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);

            builder.HasOne(x => x.ApprovedByUser)
                .WithMany()
                .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                .HasForeignKey(x => new { x.ApprovedBy })
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);
        }
    }
}
