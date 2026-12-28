namespace overloading;


public class Calculator
{
    // Method 1
    public int Add(int a, int b)
    {
        return a + b;
    }

    // Method 2
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    // Method 3
    public double Add(double a, double b)
    {
        return a + b;
    }
}

