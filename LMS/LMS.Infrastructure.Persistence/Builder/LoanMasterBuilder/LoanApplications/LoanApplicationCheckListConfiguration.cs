using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationCheckListConfiguration : BaseEntityConfiguration<LoanApplicationCheckList>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationCheckList> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationCheckList> builder)
        {
            builder.ToTable("LoanApplicationCheckList");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CheckListValue)
                   .HasMaxLength(5);
            builder.Property(x => x.IsMandatory)
                   .HasColumnType("char(1)")
                   .IsRequired(true);
            builder.Property(x => x.CheckedValue)
                   .HasColumnType("char(1)")
                   .IsRequired(false);
            builder.Property(x => x.CheckedBy)
                   .HasMaxLength(50);
            builder.Property(x => x.CheckedDate)
                   .HasColumnType("datetime")
                   .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationCheckList> builder)
        {
            builder.HasOne(x => x.CheckListType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CheckListId, x.CheckListValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationCheckList> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationCheckLists)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.LoanApplicant)
                   .WithMany(ne => ne.LoanApplicationCheckLists)
                   .HasForeignKey(fk => fk.LoanApplicantId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
