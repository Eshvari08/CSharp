// using System;
// using overloading;


// class Program
// {
//     static void Main(string[] args)
//     {
//         Calculator obj = new Calculator();

//         Console.WriteLine(obj.Add(10, 20));

//         Console.WriteLine(obj.Add(10, 20, 30));

//         Console.WriteLine(obj.Add(10.5, 20.5));
//     }
// }
 using overriding;
class Program
{
    static void Main(string[] args)
    {
        Animal a;

        a = new Dog();
        a.Sound();

        a = new Cat();
        a.Sound();

        a = new Cow();
        a.Sound();
    }
}

