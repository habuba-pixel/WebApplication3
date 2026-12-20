using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Configurations;
using WebApplication3.Entities;

namespace WebApplication3.Contexts.Configurations
{
    public class MemberConfiguration :GymUserConfiguration<Member> , IEntityTypeConfiguration<Member>
    {
      public new void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.CreatedAt).HasColumnName("Join Date")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
