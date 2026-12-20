using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        void IEntityTypeConfiguration<Membership>.Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
