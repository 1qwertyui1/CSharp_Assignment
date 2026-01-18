using System;

namespace SimpleBankSystem
{
    class Program
    {
        static decimal balance = 1000.00m; 
        static string correctPin = "1234"; 
        static int attempts = 0;
        static int maxAttempts = 3;

        static void Main()
        {
            
            while (attempts < maxAttempts)
            {
                Console.Write("Enter your PIN: ");
                string inputPin = Console.ReadLine();

                if (inputPin == correctPin)
                {
                    Console.WriteLine("Login successful!\n");
                    BankingMenu();
                    return; 
                }
                else
                {
                    attempts++;
                    Console.WriteLine($"Incorrect PIN. Attempts remaining: {maxAttempts - attempts}\n");
                }
            }

            Console.WriteLine("Too many incorrect attempts. Account locked.");
        }

        static void BankingMenu()
        {
            while (true)
            {
                Console.WriteLine("===== Simple Banking System =====");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Balance Inquiry");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Deposit();
                        break;
                    case "2":
                        Withdraw();
                        break;
                    case "3":
                        BalanceInquiry();
                        break;
                    case "4":
                        Console.WriteLine("Thank you for using the Simple Banking System!");
                        return; 
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.\n");
                        break;
                }
            }
        }

        static void Deposit()
        {
            Console.Write("Enter amount to deposit: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposit successful! New balance: {balance:C}\n");
            }
            else
            {
                Console.WriteLine("Invalid amount. Please enter a positive number.\n");
            }
        }

        static void Withdraw()
        {
            Console.Write("Enter amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Withdrawal successful! New balance: {balance:C}\n");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!\n");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount. Please enter a positive number.\n");
            }
        }

        static void BalanceInquiry()
        {
            Console.WriteLine($"Your current balance is: {balance:C}\n");
        }
    }
}
