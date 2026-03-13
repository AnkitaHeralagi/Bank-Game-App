using System;
using Bank_Game_App;
class Program
{
    static void Main()
    {
        Random random = new Random();
        BankAccount acc1 = new BankAccount("Account1", random.Next(2000, 6000));
        BankAccount acc2 = new BankAccount("Account2", random.Next(2000, 6000));

        Console.WriteLine($"Account1 Starting Balance: {acc1.Balance}");
        Console.WriteLine($"Account2 Starting Balance: {acc2.Balance}");

        for (int round = 1; round <= 3; round++)
        {
            Console.WriteLine($"\nRound {round}");

            string action1;

            while (true)
            {
                Console.Write("Account1: Withdraw or Deposit (w/d): ");
                action1 = Console.ReadLine()!.Trim().ToLower();

                if (action1 == "w" || action1 == "d")
                    break;

                Console.WriteLine("Invalid input! Please enter only 'w' or 'd'.");
            }
            Console.Write("Enter Amount: ");
            double amount1 = Convert.ToDouble(Console.ReadLine());

            if (action1 == "w")
                acc1.Withdraw(amount1);
            else if (action1 == "d")
                acc1.Deposit(amount1);

            string action2;

            while (true)
            {
                Console.Write("Account2: Withdraw or Deposit (w/d): ");
                action2 = Console.ReadLine()!.Trim().ToLower();

                if (action2 == "w" || action2 == "d")
                    break;

                Console.WriteLine("Invalid input! Please enter only 'w' or 'd'.");
            }

            Console.Write("Enter Amount: ");
            double amount2 = Convert.ToDouble(Console.ReadLine());

            if (action2 == "w")
                acc2.Withdraw(amount2);
            else if (action2 == "d")
                acc2.Deposit(amount2);
        }
        Console.WriteLine("\nFinal Balances:");
        Console.WriteLine("Account1: {acc1.Balance}");
        Console.WriteLine("Account2: {acc2.Balance}");

        if (acc1.Balance > acc2.Balance)
            Console.WriteLine("Account1 Wins!");
        else if (acc2.Balance > acc1.Balance)
            Console.WriteLine("Account2 Wins!");
        else
            Console.WriteLine("It's a Tie!");
    }
}
