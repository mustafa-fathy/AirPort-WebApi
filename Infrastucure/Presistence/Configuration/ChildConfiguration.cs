using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Presistence.Configuration
{
    public class ChildConfiguration : IEntityTypeConfiguration<Child>
    {
        public void Configure(EntityTypeBuilder<Child> builder)
        {
            builder.ToTable("Child");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id)
               .IsRequired();

            builder.Property(e => e.PassportNo)
                .HasMaxLength(20);
        }
    }
}
