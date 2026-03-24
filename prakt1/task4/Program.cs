using System;
using System.Collections.Generic;

class Program
{
    static double Add(double a, double b) => a + b;
    static double Multiply(double a, double b) => a * b;

    static void Main()
    {
        // 1. Використання Func замість власного делегата
        Func<double, double, double> op = Add;
        Console.WriteLine($"Func Add: {op(10, 5)}");

        op = Multiply;
        Console.WriteLine($"Func Multiply: {op(10, 5)}");

        Console.WriteLine(new string('-', 20));

        // 2. Використання Predicate з FindAll
        List<string> students = new List<string> { "Олексій", "Анна", "Олександр", "Марія", "Олег" };

        // Шукаємо імена, що починаються на 'О'
        List<string> filteredStudents = students.FindAll(name => name.StartsWith("О"));

        Console.WriteLine("Студенти, чиє ім'я починається на 'О':");
        foreach (var student in filteredStudents)
        {
            Console.WriteLine(student);
        }
    }
}