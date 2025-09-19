using System.Collections.Generic;
using WebAPI.Models;
using Microsoft.EntityFrameworkCore;


namespace WebAPI.DBContext
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options) { }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Job>()
                .Property(j => j.Code)
                .HasMaxLength(50);

            modelBuilder.Entity<Location>().Property(l => l.Zip).HasMaxLength(20);
            base.OnModelCreating(modelBuilder);
        }
    }
 }

