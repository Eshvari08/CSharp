using System.Collections.Generic;

public class Catalog
{
    private List<Product> products = new List<Product>();

    // Indexer (like array access)
    public Product this[int index]
    {
        get 
        {
            if (index >= 0 && index < products.Count)
                return products[index];
            else
                throw new IndexOutOfRangeException("Invalid product index!");
        }
        set 
        {
            if (index >= 0 && index < products.Count)
                products[index] = value;
            else
                throw new IndexOutOfRangeException("Invalid product index!");
        }
    }

    // Add product to catalog
    public void AddProduct(Product p)
    {
        products.Add(p);
    }

    // Property to get number of products
    public int Count
    {
        get { return products.Count; }
    }
}

class Program
{
    static void Main()
    {
        Catalog catalog = new Catalog();

        // Adding products
        catalog.AddProduct(new Product(101, "Mouse", 500));
        catalog.AddProduct(new Product(102, "Keyboard", 800));
        catalog.AddProduct(new Product(103, "Monitor", 7000));

        // Access using indexer
        Console.WriteLine("First Product: " + catalog[0]);

        // Modify using indexer
        catalog[1] = new Product(202, "Mechanical Keyboard", 1500);

        Console.WriteLine("\nAll Products:");
        for (int i = 0; i < catalog.Count; i++)
        {
            Console.WriteLine(catalog[i]);
        }
    }
}