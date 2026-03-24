using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Папка для тестування (створіть її перед запуском або змініть шлях)
        string cachePath = @"C:\TestCache";

        // Створюємо тестові дані, щоб було що видаляти
        Directory.CreateDirectory(cachePath);
        File.WriteAllText(Path.Combine(cachePath, "test1.tmp"), "Дані");
        Directory.CreateDirectory(Path.Combine(cachePath, "SubCache"));
        File.WriteAllText(Path.Combine(cachePath, "SubCache", "test2.tmp"), "Більше даних");

        Console.WriteLine("--- Очищення з рекурсією ---");
        var resultRec = ClearCacheRecursive(cachePath);
        Console.WriteLine($"Видалено файлів: {resultRec.Count}, Сумарний розмір: {resultRec.Size} байт");

        // Знову створюємо тестові дані для другого методу
        File.WriteAllText(Path.Combine(cachePath, "test1.tmp"), "Дані");
        File.WriteAllText(Path.Combine(cachePath, "SubCache", "test2.tmp"), "Більше даних");

        Console.WriteLine("\n--- Очищення БЕЗ рекурсії (ітеративно) ---");
        var resultIter = ClearCacheIterative(cachePath);
        Console.WriteLine($"Видалено файлів: {resultIter.Count}, Сумарний розмір: {resultIter.Size} байт");
    }

    // Варіант 1: З рекурсією
    static (int Count, long Size) ClearCacheRecursive(string path)
    {
        int count = 0;
        long size = 0;

        if (!Directory.Exists(path)) return (0, 0);

        DirectoryInfo dir = new DirectoryInfo(path);

        // Видаляємо файли
        foreach (FileInfo file in dir.GetFiles())
        {
            size += file.Length;
            count++;
            file.Delete();
        }

        // Заходимо в кожну підпапку і викликаємо цей самий метод
        foreach (DirectoryInfo subDir in dir.GetDirectories())
        {
            var subResult = ClearCacheRecursive(subDir.FullName);
            count += subResult.Count;
            size += subResult.Size;
        }

        return (count, size);
    }

    // Варіант 2: Без рекурсії (за допомогою Stack)
    static (int Count, long Size) ClearCacheIterative(string rootPath)
    {
        int count = 0;
        long size = 0;

        if (!Directory.Exists(rootPath)) return (0, 0);

        // Стек працює за принципом LIFO (Останній зайшов - перший вийшов)
        Stack<string> dirs = new Stack<string>();
        dirs.Push(rootPath);

        while (dirs.Count > 0)
        {
            string currentDir = dirs.Pop();

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(currentDir);

                foreach (FileInfo file in dirInfo.GetFiles())
                {
                    size += file.Length;
                    count++;
                    file.Delete();
                }

                // Додаємо підпапки в стек для подальшого обходу
                foreach (DirectoryInfo subDir in dirInfo.GetDirectories())
                {
                    dirs.Push(subDir.FullName);
                }
            }
            catch (UnauthorizedAccessException) { /* Ігноруємо закриті папки */ }
        }

        return (count, size);
    }
}