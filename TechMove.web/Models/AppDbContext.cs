using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Models;

namespace TechMove.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasData(
                new Client
                {
                    Id = 1,
                    Name = "Zim Freight Co",
                    ContactDetails = "zimfreight@email.com",
                    Region = "Southern Africa"
                },
                new Client
                {
                    Id = 2,
                    Name = "EuroLogix GmbH",
                    ContactDetails = "info@eurologix.de",
                    Region = "Europe"
                }
            );
        }
    }
}