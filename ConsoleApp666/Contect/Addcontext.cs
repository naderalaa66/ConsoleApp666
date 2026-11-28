//using ConsoleApp666.Configuration;
//using ConsoleApp666.Models;
using ConsoleApp666.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp666.Contect
{
    internal class Addcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=NationalBankManagementSystem;Trusted_Connection=true;TrustServerCertificate=true");
            //optionsBuilder.UseLazyLoadingProxies(x=>x.IgnoreNonVirtualNavigations());
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new StudentcourcesConfiguration());

        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Account> Accountss { get; set; }
        public  DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }












    }
}
