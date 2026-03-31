using System.IO;

namespace TimerApp
{
    public class Logger
    {
        private string path = "log.txt";

        public void Subscribe(BankAccount account)
        {
            account.BalanceChanged += OnBalanceChanged;
        }

        private void OnBalanceChanged(decimal balance)
        {
            File.AppendAllText(path, $"Баланс: {balance}\n");
        }
    }
}