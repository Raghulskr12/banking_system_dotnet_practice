using BankingSystem.Models;
using BankingSystem.Services;

BankAccount account = new BankAccount("Raghul", 5000);

BankService bankService = new BankService(account);



bankService.Deposit(1000);
bankService.Withdraw(500);
bankService.CheckBalance();