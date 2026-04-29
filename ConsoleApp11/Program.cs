using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace ConsoleApp5
{
    

    public class Branch
    {
        public int Id { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }

        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        public List<Account> Accounts { get; set; } = new List<Account>();
    }

    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public Branch Branch { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime DOB { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string CustomerType { get; set; }

        public List<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }

    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public List<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }

    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }

        public string OwnershipRole { get; set; }
        public bool AccountStatus { get; set; }
    }

    

    public class BankContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerAccount>()
                .HasKey(x => new { x.CustomerId, x.AccountId });

            modelBuilder.Entity<Branch>()
                .HasOne(x => x.Manager)
                .WithOne(x => x.Branch)
                .HasForeignKey<Branch>(x => x.ManagerId);

            // Seed Data
            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed@bank.com" },
                new Manager { Id = 2, FullName = "Sara Ali", Email = "sara@bank.com" }
            );

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, BranchCode = "BR01", BranchName = "Cairo Branch", Address = "Cairo", ManagerId = 1 },
                new Branch { Id = 2, BranchCode = "BR02", BranchName = "Alex Branch", Address = "Alex", ManagerId = 2 }
            );
        }
    }

    

    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new BankContext();
            db.Database.EnsureCreated();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== BANK MENU =====");
                Console.WriteLine("1 Add Customer");
                Console.WriteLine("2 Open Account");
                Console.WriteLine("3 Update Account Status");
                Console.WriteLine("4 Remove Account from Customer");
                Console.WriteLine("5 List Customers with Accounts");
                Console.WriteLine("0 Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCustomer(db);
                        break;

                    case "2":
                        OpenAccount(db);
                        break;

                    case "3":
                        UpdateStatus(db);
                        break;

                    case "4":
                        RemoveAccount(db);
                        break;

                    case "5":
                        ListCustomers(db);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }

        

        static void AddCustomer(BankContext db)
        {
            try
            {
                Customer c = new Customer();

                Console.Write("Full Name: ");
                c.FullName = Console.ReadLine();

                Console.Write("National ID: ");
                c.NationalId = Console.ReadLine();

                Console.Write("DOB (yyyy-mm-dd): ");
                c.DOB = DateTime.Parse(Console.ReadLine());

                Console.Write("Email: ");
                c.Email = Console.ReadLine();

                Console.Write("Phone: ");
                c.Phone = Console.ReadLine();

                Console.Write("Address: ");
                c.Address = Console.ReadLine();

                Console.Write("Type (Individual/Business): ");
                c.CustomerType = Console.ReadLine();

                db.Customers.Add(c);
                db.SaveChanges();

                Console.WriteLine("Customer Added.");
            }
            catch
            {
                Console.WriteLine("Invalid Input.");
            }

            Pause();
        }

        static void OpenAccount(BankContext db)
        {
            try
            {
                Console.Write("Account Number: ");
                string accNo = Console.ReadLine();

                Console.Write("Account Type: ");
                string type = Console.ReadLine();

                Console.Write("Branch Code: ");
                string code = Console.ReadLine();

                var branch = db.Branches.FirstOrDefault(x => x.BranchCode == code);

                if (branch == null)
                {
                    Console.WriteLine("Branch not found.");
                    Pause();
                    return;
                }

                Console.Write("Customer Id: ");
                int custId = int.Parse(Console.ReadLine());

                var customer = db.Customers.Find(custId);

                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    Pause();
                    return;
                }

                Console.Write("Ownership Role: ");
                string role = Console.ReadLine();

                Account acc = new Account
                {
                    AccountNumber = accNo,
                    AccountType = type,
                    Balance = 0,
                    IsActive = true,
                    BranchId = branch.Id
                };

                db.Accounts.Add(acc);
                db.SaveChanges();

                CustomerAccount ca = new CustomerAccount
                {
                    CustomerId = custId,
                    AccountId = acc.Id,
                    OwnershipRole = role,
                    AccountStatus = true
                };

                db.CustomerAccounts.Add(ca);
                db.SaveChanges();

                Console.WriteLine("Account Opened.");
            }
            catch
            {
                Console.WriteLine("Invalid Input.");
            }

            Pause();
        }

        static void UpdateStatus(BankContext db)
        {
            Console.Write("Account Number: ");
            string no = Console.ReadLine();

            Console.Write("Customer Id: ");
            int id = int.Parse(Console.ReadLine());

            var acc = db.Accounts.FirstOrDefault(x => x.AccountNumber == no);

            if (acc == null)
            {
                Console.WriteLine("Account not found.");
                Pause();
                return;
            }

            var row = db.CustomerAccounts
                .FirstOrDefault(x => x.AccountId == acc.Id && x.CustomerId == id);

            if (row == null)
            {
                Console.WriteLine("Relation not found.");
                Pause();
                return;
            }

            row.AccountStatus = !row.AccountStatus;
            db.SaveChanges();

            Console.WriteLine("Status Updated.");
            Pause();
        }

        static void RemoveAccount(BankContext db)
        {
            Console.Write("Account Number: ");
            string no = Console.ReadLine();

            Console.Write("Customer Id: ");
            int id = int.Parse(Console.ReadLine());

            var acc = db.Accounts.FirstOrDefault(x => x.AccountNumber == no);

            if (acc == null)
            {
                Console.WriteLine("Account not found.");
                Pause();
                return;
            }

            var row = db.CustomerAccounts
                .FirstOrDefault(x => x.AccountId == acc.Id && x.CustomerId == id);

            if (row != null)
            {
                db.CustomerAccounts.Remove(row);
                db.SaveChanges();
                Console.WriteLine("Removed.");
            }

            Pause();
        }

        static void ListCustomers(BankContext db)
        {
            var customers = db.Customers
                .Include(x => x.CustomerAccounts)
                .ThenInclude(x => x.Account)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"Customer: {c.FullName}");

                foreach (var a in c.CustomerAccounts)
                {
                    Console.WriteLine($"   Account: {a.Account.AccountNumber} - {a.Account.AccountType}");
                }

                Console.WriteLine("--------------------------------");
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}