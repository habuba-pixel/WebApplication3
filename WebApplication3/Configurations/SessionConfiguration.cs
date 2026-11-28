using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;

namespace WebApplication3.Contexts.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        void IEntityTypeConfiguration<Session>.Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(e => e.CreatedAt)
                 .HasComputedColumnSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCapacity","Capacity between 1 and 25 ");
                t.HasCheckConstraint("SesssionEndDate", "EndDate>StartDate");
            });

            builder.HasOne(t => t.Trainer)
                .WithMany(s => s.Sessions)
                .HasForeignKey(t => t.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
                }
    }
}
