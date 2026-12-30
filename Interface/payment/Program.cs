using System;
using Payment;

class Program
{
    static void Main(string[] args)
    {
        IPayment Payment;

        Payment =new UpiPayment();
        Payment.Pay(1000);

        Payment =new CreditCardPayment();
        Payment.Pay(2000);

        Payment =new NetBankingPayment();
        Payment.Pay(3000);

    }
}