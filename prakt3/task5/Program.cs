using System;
using System.IO;
using System.Linq;

class Program
{
    // Масив args зберігає аргументи командного рядка
    static void Main(string[] args)
    {
        string path;

        // Перевіряємо, чи передали шлях при запуску (напр: analyzer.exe C:\Test)
        if (args.Length > 0)
        {
            path = args[0];
        }
        else
        {
            // Якщо запустили без аргументів, просимо ввести
            Console.Write("Введіть шлях до папки: ");
            path = Console.ReadLine();
        }

        if (!Directory.Exists(path))
        {
            Console.WriteLine("Помилка: вказаного шляху не існує.");
            return;
        }

        try
        {
            DirectoryInfo dirInfo = new DirectoryInfo(path);

            var allDirs = dirInfo.GetDirectories("*", SearchOption.AllDirectories);
            var allFiles = dirInfo.GetFiles("*", SearchOption.AllDirectories);

            int foldersCount = allDirs.Length;
            int filesCount = allFiles.Length;
            long totalSizeBytes = allFiles.Sum(f => f.Length);
            double totalSizeMB = totalSizeBytes / 1024.0 / 1024.0;

            FileInfo largestFile = allFiles.OrderByDescending(f => f.Length).FirstOrDefault();
            string largestFileName = largestFile != null ? largestFile.Name : "Немає файлів";

            Console.WriteLine($"Folders: {foldersCount}");
            Console.WriteLine($"Files: {filesCount}");
            Console.WriteLine($"Total size: {totalSizeMB:F2} MB");
            Console.WriteLine($"Largest file: {largestFileName}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Помилка: Немає прав доступу до деяких вкладених папок.");
        }
    }
}