using encapsulation;
class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        account.Deposit(1000);
        account.CheckBalance();
    }
}