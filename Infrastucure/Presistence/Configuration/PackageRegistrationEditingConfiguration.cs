using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Presistence.Configuration
{
    public class PackageRegistrationEditingConfiguration : IEntityTypeConfiguration<PackageRegistrationEditing>
    {
        public void Configure(EntityTypeBuilder<PackageRegistrationEditing> builder)
        {
            builder.ToTable("PackageRegistrationEditing");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Email).HasMaxLength(500)
              .IsRequired();

            builder.Property(x => x.PhoneNumber).HasMaxLength(20)
             .IsRequired();

            builder.Property(a => a.Deleted).HasDefaultValue(false);
            builder.Property(a => a.Active).HasDefaultValue(true);
            builder.HasQueryFilter(a => !a.Deleted);
            builder.Property(a => a.CreatedById).HasMaxLength(50).IsRequired();
            builder.Property(b => b.CreationDate).HasColumnType("DATETIME").HasDefaultValueSql("GETDATE()").IsRequired();
            builder.Property(b => b.ModificationDate).HasColumnType("DATETIME");
            builder.Property(a => a.ModifiedById).HasMaxLength(50);
        }
    }
}
