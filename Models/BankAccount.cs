namespace BankingSystem.Models
{
    public class BankAccount
    {
        public string AccountHolder;

        
        public double Balance { get; set; }

        public BankAccount(string accountHolder, double balance)
        {
            AccountHolder = accountHolder;
            Balance = balance;
        }
    }
}