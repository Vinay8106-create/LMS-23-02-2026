using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookNotesConfiguration : BaseEntityConfiguration<DepositBookNotes>
    {

        public override void Configure(EntityTypeBuilder<DepositBookNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBookNotes> builder)
        {
            builder.ToTable("DepositBookNotes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.EnteredDate).HasColumnType("datetime");
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.EnteredBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.Notes).HasMaxLength(2000).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBookNotes> builder)
        {
            builder.HasOne(re => re.depositBook)
                  .WithMany(ne => ne.depositBookNotess)
                  .HasForeignKey(fk => fk.DepositBookId)
                  .IsRequired(true)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.EnteredUser)
                  .WithMany()
                  .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                  .HasForeignKey(x => new { x.EnteredBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookNotes> builder)
        {
            builder.HasOne(x => x.status).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);
        }
    }
}
