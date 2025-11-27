using InheritanceMapping.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceMapping.DBContexts
{
    internal class PaymentDB : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-O072EL3\\SQLEXPRESS;Database=Payment_DB;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>().UseTptMappingStrategy().ToTable("Payment");
            modelBuilder.Entity<CashPayment>().ToTable("CashPayment");
            modelBuilder.Entity<CreditCardPayment>().ToTable("CreditCardPayment");

        }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CashPayment> CashPayments { get; set; }
        public DbSet<CreditCardPayment> CreditCardPayments { get; set; }
    }
}
