using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Configurations;
using WebApplication3.Entities;

namespace WebApplication3.Contexts.Configurations
{
    public class MemberConfiguration :GymUserConfiguration<Memeber> , IEntityTypeConfiguration<Memeber>
    {
      public new void Configure(EntityTypeBuilder<Memeber> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.CreatedAt).HasColumnName("Join Date")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
