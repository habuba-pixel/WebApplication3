using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        void IEntityTypeConfiguration<Plan>.Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(t => t.CreatedAt)
                 .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("PlanDurationDays", "DurationDays between 1 and 365");
            });
        }
    }
}
