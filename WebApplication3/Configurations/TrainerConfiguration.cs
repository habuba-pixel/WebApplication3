using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Configurations
{
    public class TrainerConfiguration :GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
