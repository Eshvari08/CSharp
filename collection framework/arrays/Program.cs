public class Program
{
    public static void Main(string[] args)
    {
        // Creating Product Array
        Product[] products = new Product[5]
        {
            new Product(101, "Mouse", 500),
            new Product(102, "Keyboard", 800),
            new Product(103, "Monitor", 7000),
            new Product(104, "Laptop", 55000),
            new Product(105, "Pen Drive", 700)
        };

        // Displaying Products
        Console.WriteLine("Product Details");

        foreach (Product product in products)
        {
            Console.WriteLine("ID: " + product.Id);
            Console.WriteLine("Name: " + product.Name);
            Console.WriteLine("Price: " + product.Price);
        }
    }
}
