using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(e => e.Name)
               .HasColumnType("nvarchar")
               .HasMaxLength(50);

            builder.Property(e => e.Phone)
                .HasColumnType("nvarchar")
                .HasMaxLength(11);
            builder.HasIndex(e => e.Email).IsUnique();
            builder.HasIndex(e => e.Phone).IsUnique();

            builder.ComplexProperty(e => e.Address);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CheckEmail", "Email like '_%@_%.%'");
                t.HasCheckConstraint("CheckPhone", "Len(Phone)=11 and Phone like '010%' or Phone like '011%' or Phone like '015%'");
            });
        }
    }
}
