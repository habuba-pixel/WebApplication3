using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApplication3.Entities;

namespace WebApplication3.Contexts
{
    public class GymDbcontext : DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        // optionsBuilder.UseSqlServer("Server=. ; DataBase=GymDB ; Trusted_Connection=true; TrustServerCertificate=true");

        //}

        public GymDbcontext(DbContextOptions<GymDbcontext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> members { get; set; }
        public DbSet<Plan> plans { get; set; } 
        public DbSet<Session> sessions { get; set; }
        public DbSet<Trainer> trainers { get; set; }
        public DbSet<Membership> memberships { get; set; }
    }
}
