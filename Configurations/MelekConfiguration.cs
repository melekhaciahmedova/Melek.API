using MelekProject.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MelekProject.API.Configurations
{
    public class MelekConfiguration : IEntityTypeConfiguration<Melek>
    {
        public void Configure(EntityTypeBuilder<Melek> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.Id)
.HasColumnType("uniqueidentifier")                .IsRequired();

            builder.Property(x => x.FullName)
.HasColumnType("nvarchar(150)").HasMaxLength(150)                .IsRequired();

            builder.Property(x => x.IsDeleted)
.HasColumnType("bit")                .IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.Property(x => x.CreatedAt)
.HasColumnType("datetime2")                .IsRequired();
        }
    }
}