using System;
using System.Collections.Generic;
using System.Text;

namespace BankAppPrac
{
    internal class Account
    {
        public int Balance { get; set; }
        
        
        public void Deposit(int amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Invalid deposit amount, please enter a positive value");
            }
            else
            {
                Balance += amount;
                Console.WriteLine($"Deposit successful, new balance : {Balance}");
            }
        }
    }
}
