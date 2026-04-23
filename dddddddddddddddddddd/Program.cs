using System;

namespace dddddddddddddddddddd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Services = new Services();

            while (true)
            {
                Console.WriteLine("=== Bank Management System ===");
                Console.WriteLine("1) Add New Customer");
                Console.WriteLine("2) Open New Account");
                Console.WriteLine("3) Update Account Status");
                Console.WriteLine("4) Remove Account From Customer");
                Console.WriteLine("5) List Customers With Accounts");
                Console.WriteLine("0) Exit");
                Console.Write("Choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input!");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        Services.AddCustomer();
                        break;

                    case 2:
                        Services.OpenAccount();
                        break;

                    case 3:
                        Services.UpdateAccountStatus();
                        break;

                    case 4:
                        Services.RemoveAccount();
                        break;

                    case 5:
                        Services.ListCustomersWithAccounts();
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }
    }
}