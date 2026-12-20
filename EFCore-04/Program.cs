using System.Globalization;
using Microsoft.EntityFrameworkCore;
using EFCore_04.Enums;
using EFCore_04.Models;

namespace EFCore_04;

internal class Program
{
    private static void Main()
    {
        var optionsBuilder = new DbContextOptionsBuilder<BankDbContext>();
        optionsBuilder.UseSqlServer("Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True;");

        using var context = new BankDbContext(optionsBuilder.Options);
        context.Database.Migrate();

        var running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("        National Bank Management        ");
            Console.WriteLine("========================================");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status (Active / Closed)");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
            Console.Write("Enter choice: ");

            var input = Console.ReadLine()?.Trim();

            if (!int.TryParse(input, out var choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Pause();
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddCustomer(context);
                    break;
                case 2:
                    OpenAccount(context);
                    break;
                case 3:
                    UpdateAccountStatus(context);
                    break;
                case 4:
                    RemoveAccountFromCustomer(context);
                    break;
                case 5:
                    ListCustomersWithAccounts(context);
                    break;
                case 0:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select an option from the menu.");
                    break;
            }

            if (running)
            {
                Pause();
            }
        }
    }

    private static void AddCustomer(BankDbContext context)
    {
        Console.WriteLine("Add New Customer");

        var fullName = ReadRequiredString("Full Name: ");
        var nationalId = ReadRequiredString("National ID: ");
        var dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");
        var email = ReadRequiredString("Email: ");
        var phone = ReadRequiredString("Phone: ");
        var address = ReadRequiredString("Address: ");

        Console.WriteLine("Customer Type:");
        Console.WriteLine("1) Individual");
        Console.WriteLine("2) Business");
        var typeChoice = ReadChoiceInRange("Choice: ", 1, 2);

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business
        };

        context.Customers.Add(customer);
        context.SaveChanges();

        Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
    }

    private static void OpenAccount(BankDbContext context)
    {
        Console.WriteLine("Open New Account");

        var accountNumber = ReadRequiredString("Account Number: ");

        Console.WriteLine("Account Type:");
        Console.WriteLine("1) Savings");
        Console.WriteLine("2) Current");
        Console.WriteLine("3) Business");
        var accountTypeChoice = ReadChoiceInRange("Choice: ", 1, 3);

        var branchCode = ReadRequiredString("Branch Code: ");
        var customerId = ReadInt("Customer Id: ");

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("1) Primary");
        Console.WriteLine("2) CoHolder");
        var roleChoice = ReadChoiceInRange("Choice: ", 1, 2);

        Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
        var customer = context.Customers.FirstOrDefault(c => c.Id == customerId);

        if (branch is null || customer is null)
        {
            Console.WriteLine("Branch or customer does not exist.");
            return;
        }

        var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        if (account is null)
        {
            account = new Account
            {
                AccountNumber = accountNumber,
                CurrentBalance = 0m,
                AccountType = (AccountType)accountTypeChoice,
                OpeningDate = DateTime.UtcNow,
                BranchCode = branch.Code
            };
            context.Accounts.Add(account);
        }

        var existingLink = context.CustomerAccounts
            .FirstOrDefault(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);

        if (existingLink is not null)
        {
            Console.WriteLine("This customer is already linked to this account.");
            return;
        }

        var role = roleChoice == 1 ? OwnershipRole.Primary : OwnershipRole.CoHolder;

        var customerAccount = new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.UtcNow,
            AccountStatus = AccountStatus.Active
        };

        context.CustomerAccounts.Add(customerAccount);
        context.SaveChanges();

        Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
    }

    private static void UpdateAccountStatus(BankDbContext context)
    {
        Console.WriteLine("Update Account Status");

        var accountNumber = ReadRequiredString("Account Number: ");
        var customerId = ReadInt("Customer Id: ");

        var customerAccount = context.CustomerAccounts
            .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (customerAccount is null)
        {
            Console.WriteLine("Account ownership record not found.");
            return;
        }

        Console.WriteLine("New Status:");
        Console.WriteLine("1) Active");
        Console.WriteLine("2) Closed");
        var statusChoice = ReadChoiceInRange("Choice: ", 1, 2);

        customerAccount.AccountStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;
        context.SaveChanges();

        Console.WriteLine($"Status updated to {customerAccount.AccountStatus}.");
    }

    private static void RemoveAccountFromCustomer(BankDbContext context)
    {
        Console.WriteLine("Remove Account From Customer");

        var accountNumber = ReadRequiredString("Account Number: ");
        var customerId = ReadInt("Customer Id: ");

        var customerAccount = context.CustomerAccounts
            .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (customerAccount is null)
        {
            Console.WriteLine("Account ownership record not found.");
            return;
        }

        context.CustomerAccounts.Remove(customerAccount);
        context.SaveChanges();

        Console.WriteLine("Ownership link deleted.");

        var hasRemainingOwners = context.CustomerAccounts
            .Any(ca => ca.AccountNumber == accountNumber);

        if (!hasRemainingOwners)
        {
            var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (account is not null)
            {
                context.Accounts.Remove(account);
                context.SaveChanges();
                Console.WriteLine($"That was the last owner account '{accountNumber}' was also removed.");
            }
        }
    }

    private static void ListCustomersWithAccounts(BankDbContext context)
    {
        Console.WriteLine("All Customers");

        var customers = context.Customers
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("  (no accounts)");
                continue;
            }

            foreach (var ca in customer.CustomerAccounts)
            {
                var typeTag = ca.Account.AccountType switch
                {
                    AccountType.Savings => "SAV",
                    AccountType.Current => "CUR",
                    AccountType.Business => "BUS",
                    _ => ca.Account.AccountType.ToString().ToUpperInvariant()
                };

                Console.WriteLine(
                    $"  {ca.AccountNumber}-{typeTag} {ca.Account.AccountType} Balance: {ca.Account.CurrentBalance:N2} {ca.OwnershipType} {ca.AccountStatus} @{ca.Account.Branch.Name}");
            }
        }
    }

    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
            Console.WriteLine("Value cannot be empty. Try again.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out var value))
            {
                return value;
            }
            Console.WriteLine("Invalid number. Try again.");
        }
    }

    private static int ReadChoiceInRange(string prompt, int min, int max)
    {
        while (true)
        {
            var value = ReadInt(prompt);
            if (value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Choose a number between {min} and {max}.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }
            Console.WriteLine("Invalid date format. Use yyyy-MM-dd.");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }
}