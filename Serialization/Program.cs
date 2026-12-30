//


using System;
using System.IO;
using System.Text.Json;

namespace serialization;

class Program
{
    static void Main()
    {
        // Read JSON file
        string jsonData = File.ReadAllText("student.json");

        // Deserialization
        Student student = JsonSerializer.Deserialize<Student>(jsonData)!;

        // Display data
        Console.WriteLine("Student Details");
        Console.WriteLine("ID: " + student.Id);
        Console.WriteLine("Name: " + student.Name);
        Console.WriteLine("Age: " + student.Age);
    }
}