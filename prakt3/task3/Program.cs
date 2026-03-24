using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до папки для пошуку найбільшого файлу: ");
        string path = Console.ReadLine();

        if (Directory.Exists(path))
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(path);

                // Отримуємо всі файли включно з підпапками
                FileInfo[] allFiles = dirInfo.GetFiles("*", SearchOption.AllDirectories);

                if (allFiles.Length > 0)
                {
                    // Використовуємо LINQ для швидкого пошуку найбільшого файлу
                    FileInfo largestFile = allFiles.OrderByDescending(f => f.Length).First();

                    Console.WriteLine("\nНайбільший файл знайдено:");
                    Console.WriteLine($"Name: {largestFile.Name}");
                    Console.WriteLine($"Size: {largestFile.Length / 1024.0 / 1024.0:F2} MB ({largestFile.Length} байт)");
                    Console.WriteLine($"Path: {largestFile.FullName}");
                }
                else
                {
                    Console.WriteLine("У вказаній папці немає файлів.");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка доступу. Ви намагаєтесь просканувати системні папки без прав адміністратора.");
            }
        }
        else
        {
            Console.WriteLine("Шлях не знайдено.");
        }
    }
}