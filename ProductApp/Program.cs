using ProductApp;
class Program
{
 static void Main(string[]args)
    {
        Product p1=new Product();

        p1.ID=1;
        p1.Name="LAPTOP";

        Console.WriteLine("Product Details");

        Console.WriteLine(p1.ID);
        Console.WriteLine(p1.Name);

    }




}
