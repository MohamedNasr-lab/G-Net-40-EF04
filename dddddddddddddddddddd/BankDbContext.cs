using dddddddddddddddddddd.Classes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dddddddddddddddddddd
{
    internal class BankDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-PS1NMJJ\\SQLEXPRESS;DataBase=BankProject;Trusted_Connection=true;TrustServercertificate=true");
        }

        #region DbSet
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerId);

            
            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId);

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountId);

            
            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Manager>().HasData(
    new Manager { Id = 1, FullName = "Ahmed", Email = "a@a.com", PhoneNumber = "01000000000", HireDate = new DateTime(2020, 1, 1) }
);

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, Code = 100, Name = "Cairo", Address = "Nasr City", PhoneNumber = "022222", ManagerId = 1 }
            );
        }
    }
}
