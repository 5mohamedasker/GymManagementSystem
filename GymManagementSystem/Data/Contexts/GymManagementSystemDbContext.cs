using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Reflection;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementSystem.Data.Contexts
{
    public class GymManagementSystemDbContext : DbContext
    {
    
        public GymManagementSystemDbContext(DbContextOptions<GymManagementSystemDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }
    }
}
