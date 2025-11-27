using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InheritanceMapping.Models;

namespace InheritanceMapping.DBContexts
{
    internal class VehicleDB : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-O072EL3\\SQLEXPRESS;Database=Vehicle_DB;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>().UseTphMappingStrategy().HasDiscriminator<string>("Vehicle_Type")
                .HasValue<Vehicle>("Vehicle")
                .HasValue<Car>("Car")
                .HasValue<Bus>("Bus");
        }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Bus> Buses { get; set; }

    }
}
