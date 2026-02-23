using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PhotoFileConfiguration : BaseEntityConfiguration<PhotoFile>
    {
        public override void Configure(EntityTypeBuilder<PhotoFile> builder)
        {
            ConfigureModelProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<PhotoFile> builder)
        {
            builder.ToTable("PhotoFile");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.FileType).HasMaxLength(50).IsUnicode(false);
            builder.Property(d => d.FileSize).HasPrecision(18, 2);
            builder.Property(d => d.FileName).HasMaxLength(255).IsUnicode(false);
            builder.Property(d => d.RelativePath).HasMaxLength(500).IsUnicode(false);
        }
    }
}


