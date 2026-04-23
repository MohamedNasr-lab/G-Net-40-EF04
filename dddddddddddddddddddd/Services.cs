using dddddddddddddddddddd.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace dddddddddddddddddddd
{
    internal class Services
    {
        public void AddCustomer()
        {
            Console.WriteLine("--- Add New Customer ---");

            string fullName;
            do
            {
                Console.Write("Enter Full Name: ");
                fullName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(fullName))
                    Console.WriteLine("Full name cannot be empty!");

            } while (string.IsNullOrWhiteSpace(fullName));

            DateTime dob;
            while (true)
            {
                Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out dob))
                    break;

                Console.WriteLine("Invalid date format!");
            }

            string email;
            while (true)
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();

                if (IsValidEmail(email))
                    break;

                Console.WriteLine("Invalid email format!");
            }

            string phone;
            while (true)
            {
                Console.Write("Enter Phone: ");
                phone = Console.ReadLine();

                if (IsValidPhone(phone))
                    break;

                Console.WriteLine("Invalid phone number!");
            }

            string address;
            while (true)
            {
                Console.Write("Enter Address: ");
                address = Console.ReadLine();

                if (IsValidAddress(address))
                    break;

                Console.WriteLine("Address cannot be empty or too short!");
            }

            string nationalId;
            while (true)
            {
                Console.Write("Enter National ID: ");
                nationalId = Console.ReadLine();

                if (IsValidNationalId(nationalId))
                    break;

                Console.WriteLine("Invalid National ID!");
            }

            string customerType;
            while (true)
            {
                Console.WriteLine("Customer Type:");
                Console.WriteLine("1) Individual");
                Console.WriteLine("2) Business");

                Console.Write("Choice: ");
                string input = Console.ReadLine();

                if (input == "1")
                {
                    customerType = "Individual";
                    break;
                }
                else if (input == "2")
                {
                    customerType = "Business";
                    break;
                }

                Console.WriteLine("Invalid choice!");
            }

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            using (var context = new BankDbContext())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }

            Console.WriteLine("Customer added successfully!");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            Console.Clear();
        }

        public void OpenAccount()
        {
            Console.WriteLine("--- Open New Account ---");
            string accountNumber;
            do
            {
                Console.Write("Account Number : ");
                accountNumber = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(accountNumber))
                    Console.WriteLine("Account number cannot be empty!");



            }
            while (string.IsNullOrWhiteSpace(accountNumber));

            string accountType;
            while (true)
            {
                Console.WriteLine("Account Type:");
                Console.WriteLine("1) Savings");
                Console.WriteLine("2) Current");
                Console.WriteLine("3) Business");

                Console.Write("Choice :");
                string input = Console.ReadLine();
                if (input == "1")
                {
                    accountType = "Savings";
                    break;
                }
                else if (input == "2")
                {
                    accountType = "Current";
                    break;
                }
                else if (input == "3")
                {
                    accountType = "Business";
                    break;
                }
                Console.WriteLine("Invalid choice!");

            }
            int branchId;
            while (true)
            {
                Console.Write("Branch Id: ");
                if (int.TryParse(Console.ReadLine(), out branchId))
                    break;

                Console.WriteLine("Invalid input!");
            }

            int customerId;
            while (true)
            {
                Console.Write("Customer Id: ");
                if (int.TryParse(Console.ReadLine(), out customerId))
                    break;

                Console.WriteLine("Invalid input!");
            }

            string OwnerShipRole;
            while (true)
            {
                Console.WriteLine("OwnerShip Role:");
                Console.WriteLine("1) Primary");
                Console.WriteLine("2) CoHolder");

                Console.Write("Choice: ");
                string input = Console.ReadLine();

                if (input == "1")
                {
                    OwnerShipRole = "Primary";
                    break;
                }
                else if (input == "2")
                {
                    OwnerShipRole = "CoHolder";
                    break;
                }
                Console.WriteLine("Invalid choice!");
            }

            using (var context = new BankDbContext())
            {
                var branch = context.Branches.FirstOrDefault(b => b.Id == branchId);
                var customer = context.Customers.Find(customerId);

                Console.WriteLine($"Validating branch '{branchId}' and customer #{customerId}...");

                if (branch == null)
                {
                    Console.WriteLine("Branch not found!");
                    return;
                }

                if (customer == null)
                {
                    Console.WriteLine("Customer not found!");
                    return;
                }


                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0,
                    OpeningDate = DateTime.Now,
                    BranchId = branchId
                };
                context.Accounts.Add(account);
                context.SaveChanges();

                var customerAccount = new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountId = account.Id,
                    StartDate = DateTime.Now,
                    OwnershipType = OwnerShipRole,
                    IsActive = true
                };
                context.CustomerAccounts.Add(customerAccount);
                context.SaveChanges();
                Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {OwnerShipRole} owner.");
                Console.WriteLine("Press any key to return to the menu...");
                Console.ReadKey();
                Console.Clear();

            }
        }

        public void UpdateAccountStatus()
        {
            Console.WriteLine("--- Update Account Status ---");
            string accountNumber;
            do
            {
                Console.Write("Account Number : ");
                accountNumber = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(accountNumber))
                    Console.WriteLine("Account number cannot be empty!");



            }
            while (string.IsNullOrWhiteSpace(accountNumber));

            int customerId;
            while (true)
            {
                Console.Write("Customer Id : ");
                if (int.TryParse(Console.ReadLine(), out customerId))
                    break;

                Console.WriteLine("Invalid input!");
            }

            bool isActive;
            while (true)
            {
                Console.WriteLine("New Status:");
                Console.WriteLine("1) Active");
                Console.WriteLine("2) Closed");

                Console.Write("Choice :");
                string input =Console.ReadLine();

                if (input == "1")
                {
                    isActive = true;
                    break;
                }
                else if (input == "2")
                {
                    isActive = false;
                    break;
                }
                Console.WriteLine("Invalid choice!");
            }

            using (var context = new BankDbContext())
            {
                var relation = context.CustomerAccounts
            .FirstOrDefault(ca => ca.CustomerId == customerId &&
                                  ca.Account.AccountNumber == accountNumber);

                if (relation == null)
                {
                    Console.WriteLine("Account or customer not found!");
                    return;
                }
                relation.IsActive = isActive;
                context.SaveChanges();

                Console.WriteLine($"Status updated to {(isActive ? "Active" : "Closed")}.");

            }
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
        }

        public void RemoveAccount()
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            string accountNumber;
            do
            {
                Console.Write("Account Number : ");
                accountNumber = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(accountNumber))
                    Console.WriteLine("Account number cannot be empty!");



            }
            while (string.IsNullOrWhiteSpace(accountNumber));
            int customerId;
            while (true)
            {
                Console.Write("Customer Id : ");
                if (int.TryParse(Console.ReadLine(), out customerId))
                    break;

                Console.WriteLine("Invalid input!");
            }

            using (var context = new BankDbContext())
            {

                var relation = context.CustomerAccounts
                                .FirstOrDefault(ca=> ca.CustomerId == customerId &&
                                ca.Account.AccountNumber == accountNumber);
                if (relation == null)
                {
                    Console.WriteLine("Relation not found!");
                    return;
                }

                int accountid = relation.Id;
                context.CustomerAccounts.Remove(relation);
                context.SaveChanges();

                Console.WriteLine("Ownership link deleted.");

                bool hasOtherOwners = context.CustomerAccounts
                    .Any(ca => ca.AccountId == accountid);

                if (!hasOtherOwners)
                {
                    var account = context.Accounts.Find(accountid);
                    if (account != null)
                    {
                        context.Accounts.Remove(account);
                        context.SaveChanges();

                        Console.WriteLine($"That was the last owner - account '{accountNumber}' was also removed.");
                    }

                }

            }
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
        }

        public void ListCustomersWithAccounts()
        {
            using (var context = new BankDbContext())
            {
                var customers = context.Customers
                                .Include(c => c.CustomerAccounts)
                                .ThenInclude(ca => ca.Account)
                                .ToList();

                if (!customers.Any())
                {
                    Console.WriteLine("No customers found.");
                }

                else
                {
                    foreach (var customer in customers)
                    {
                        Console.WriteLine($"Customer #{customer.Id} - {customer.FullName}");

                        if (!customer.CustomerAccounts.Any())
                        {
                            Console.WriteLine("  No accounts.");
                        }
                        else
                        {
                            foreach (var ca in customer.CustomerAccounts)
                            {
                                Console.WriteLine($"  Account: {ca.Account.AccountNumber} | Type: {ca.Account.AccountType} | Status: {(ca.IsActive ? "Active" : "Closed")}");
                            }
                        }

                        Console.WriteLine();
                    }
                }

            }
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            phone = phone.Trim();

            if (!phone.All(char.IsDigit))
                return false;

            if (phone.Length != 11)
                return false;

            if (!phone.StartsWith("01"))
                return false;

            return true;
        }

        private bool IsValidAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            if (address.Trim().Length < 5)
                return false;

            return true;
        }

        private bool IsValidNationalId(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                return false;

            if (!nationalId.All(char.IsDigit))
                return false;

            if (nationalId.Length <= 14)
                return false;
            
            return true;
        }
    }
    }

