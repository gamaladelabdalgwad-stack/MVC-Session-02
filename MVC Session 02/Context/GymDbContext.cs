using Microsoft.EntityFrameworkCore;
using MVC_Session_02.Entities;
using System.Reflection;

namespace MVC_Session_02.Context
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.; Database=GymSession02; Trusted_Connection=True; TrustServerCertificate=True");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        }
        public DbSet<Member>  Members { get; set; }
        public DbSet<Plan>  Plans { get; set; }
        public DbSet<Session>  Sessions { get; set; }
        public DbSet<Trainer>  Trainers { get; set; }
        public DbSet<MemberShip>  MemberShips { get; set; }

    }
}
