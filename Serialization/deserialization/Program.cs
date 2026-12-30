using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace Deserialization;

class Program
{
    static void Main()
    {
        // Read JSON file
        string jsonData = File.ReadAllText("student.json");

        // Deserialization
        List<Student> students =
            JsonSerializer.Deserialize<List<Student>>(jsonData)!;

        // Display Student Details
        Console.WriteLine("Student Details");

        foreach (Student student in students)
        {
            Console.WriteLine("------------------");
            Console.WriteLine("ID: " + student.Id);
            Console.WriteLine("Name: " + student.Name);
            Console.WriteLine("Age: " + student.Age);
        }
    }
}