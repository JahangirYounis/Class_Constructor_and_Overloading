using System;

namespace Class_Constructor_and_Overloading
{
    internal class AccountData
    {
        private BankAccount _account;

        public AccountData()
        {
            _account = new BankAccount("Jahangir", "0348");
        }

        public void Withdraw(decimal amount)
        {
            _account.Withdraw(amount);
        }

        public void Deposit(decimal amount)
        {
            _account.Deposit(amount);
        }

        public decimal GetBalance()
        {
            return _account.Balance;
        }
    }
}
