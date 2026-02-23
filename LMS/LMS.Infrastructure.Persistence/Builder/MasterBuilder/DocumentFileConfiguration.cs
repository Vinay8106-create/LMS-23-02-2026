using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DocumentFileConfiguration : BaseEntityConfiguration<DocumentFile>
    {
        public override void Configure(EntityTypeBuilder<DocumentFile> builder)
        {
            ConfigureModelProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<DocumentFile> builder)
        {
            builder.ToTable("DocumentFile");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.FileType).HasMaxLength(250).IsUnicode(false);
            builder.Property(d => d.FileSize).HasPrecision(12, 2);
            builder.Property(d => d.RelativePath).HasMaxLength(250).IsUnicode(false);
            builder.Property(d => d.FileName).HasMaxLength(250).IsUnicode(false);
        }
    }
}


