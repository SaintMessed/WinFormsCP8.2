using System;

namespace TimerApp
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }

        public event Action<decimal> BalanceChanged;

        public void Deposit(decimal amount)
        {
            Balance += amount;
            BalanceChanged?.Invoke(Balance);
        }

        public void Withdraw(decimal amount)
        {
            Balance -= amount;
            BalanceChanged?.Invoke(Balance);
        }
    }
}