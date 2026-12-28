using System;
namespace encapsulation;

class BankAccount
{
    private int balance = 5000;

    public void Deposit(int amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public void CheckBalance()
    {
        Console.WriteLine(balance);
    }
}

