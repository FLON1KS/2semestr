using System;

class Program
{
   
    public delegate double MathOperation(double a, double b);

    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b) => a / b;

    static void Main()
    {
        MathOperation op;

        op = Add;
        Console.WriteLine($"Додавання: {op(10, 5)}");

        op = Subtract;
        Console.WriteLine($"Віднімання: {op(10, 5)}");

        op = Multiply;
        Console.WriteLine($"Множення: {op(10, 5)}");

        op = Divide;
        Console.WriteLine($"Ділення: {op(10, 5)}");
    }
}