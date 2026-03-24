using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до папки (наприклад, C:\\ або D:\\Games): ");
        string path = Console.ReadLine();

        if (Directory.Exists(path))
        {
            DirectoryInfo dirInfo = new DirectoryInfo(path);

            Console.WriteLine("\n--- Підпапки ---");
            foreach (var dir in dirInfo.GetDirectories())
            {
                Console.WriteLine($"[Папка] {dir.Name}");
            }

            Console.WriteLine("\n--- Файли ---");
            foreach (var file in dirInfo.GetFiles())
            {
                Console.WriteLine($"[Файл] {file.Name} | Розмір: {file.Length} байт | Створено: {file.CreationTime}");
            }
        }
        else
        {
            Console.WriteLine("Вказаного шляху не існує.");
        }
    }
}