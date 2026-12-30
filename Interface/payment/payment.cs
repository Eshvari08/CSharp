using System;
namespace Payment;

public interface IPayment
{
    void Pay(decimal amount);
}

public class UpiPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"UPI Payment: {amount}");
    }
}

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Credit Card Payment: {amount}");
    }
}

public class NetBankingPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Net Banking Payment: {amount}");
    }
}

