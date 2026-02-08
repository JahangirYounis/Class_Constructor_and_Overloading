using System;

namespace Class_Constructor_and_Overloading
{
    internal class BankAccount
    {
        public string AccountHolderName { get; }
        public string AccountNumber { get; }

        public decimal Balance { get; private set; }

        public BankAccount(string accountHolderName, string accountNumber)
        {
            AccountHolderName = accountHolderName;
            AccountNumber = accountNumber;
            Balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited: {amount}");
            Console.WriteLine($"Current Balance: {Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
            Console.WriteLine($"Remaining Balance: {Balance}");
        }

        public decimal GetBalance()
        {   
            Console.WriteLine($"Current Balance is: {Balance}");
            return 0;
        }
    }
}
