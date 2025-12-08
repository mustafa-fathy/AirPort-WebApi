using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Presistence.Coonfiguration
{
    public class AdultConfiguration : IEntityTypeConfiguration<Adult>
    {
        public void Configure(EntityTypeBuilder<Adult> builder)
        {
            builder.ToTable("Adult");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .IsRequired();

            builder.Property(e => e.FirstName).HasMaxLength(255)
               .IsRequired();

            builder.Property(e => e.LastName).HasMaxLength(255)
              .IsRequired();

            builder.Property(e => e.DateOfBirth)
               .IsRequired();

            builder.Property(e => e.PassportNo)
                .HasMaxLength(20);
        }
    }
}
