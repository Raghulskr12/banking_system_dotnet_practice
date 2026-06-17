using BankingSystem.Models;

namespace BankingSystem.Services
{
    public class BankService
    {
        private BankAccount account;

        public BankService(BankAccount account)
        {
            this.account = account;
        }

        public void Deposit(double amount)
        {
            account.Balance += amount;
            Console.WriteLine($"₹{amount} deposited.");
        }

        public void Withdraw(double amount)
        {
            if (amount > account.Balance)
            {
                Console.WriteLine("Insufficient Balance!");
                return;
            }

            account.Balance -= amount;
            Console.WriteLine($"₹{amount} withdrawn.");
        }

        public void CheckBalance()
        {
            Console.WriteLine($"Current Balance: ₹{account.Balance}");
        }
    }
}