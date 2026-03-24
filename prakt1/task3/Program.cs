using System;

class Program
{
    public delegate bool FilterPredicate(int number);

    // Метод, що приймає логіку через делегат
    static void FilterArray(int[] numbers, FilterPredicate predicate)
    {
        foreach (var num in numbers)
        {
            if (predicate(num))
            {
                Console.Write(num + " ");
            }
        }
        Console.WriteLine();
    }

    // Методи з логікою фільтрації
    static bool IsEven(int number) => number % 2 == 0;
    static bool IsGreaterThanFive(int number) => number > 5;

    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.Write("Парні числа: ");
        FilterArray(numbers, IsEven);

        Console.Write("Більше 5: ");
        FilterArray(numbers, IsGreaterThanFive);

        // Використання лямбда-виразу для непарних чисел (додаткове завдання)
        Console.Write("Непарні числа: ");
        FilterArray(numbers, x => x % 2 != 0);
    }
}