using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Game_App
{
    internal class BankAccount
    {
        public string AccountHolder { get; set; }
        public double Balance { get; private set; }
        public BankAccount(string holder, double startingBalance)
        {
            AccountHolder = holder;
            Balance = startingBalance;
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"{AccountHolder} deposited {amount}. Current Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"{AccountHolder} withdrew {amount}. Current Balance: {Balance}");

            }
            else
            {
                Console.WriteLine("Transaction failed. Insufficient balance.");
            }
        }
    }
}
