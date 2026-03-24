using System;
using System.IO;

class Program
{
    static void Main()
    {
        string sourceFile = "story.txt";
        string reportFile = "report.txt";

        // Створюємо тестовий файл, якщо його немає, щоб було що читати
        if (!File.Exists(sourceFile))
        {
            File.WriteAllText(sourceFile, "Привіт світ!\nЦе тестовий файл для перевірки.\nВін містить кілька рядків та слів.");
        }

        int linesCount = 0;
        int wordsCount = 0;
        int charsCount = 0;

        // Використовуємо StreamReader у блоці using для автоматичного закриття потоку
        using (StreamReader reader = new StreamReader(sourceFile))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                linesCount++;
                charsCount += line.Length; // Рахуємо символи в рядку

                // Розбиваємо рядок на масив слів, ігноруючи пробіли
                string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                wordsCount += words.Length;
            }
        }

        string report = $"Кількість рядків: {linesCount}\nКількість слів: {wordsCount}\nКількість символів: {charsCount}";

        // Записуємо статистику у файл
        File.WriteAllText(reportFile, report);

        Console.WriteLine("Аналіз завершено. Результат збережено у report.txt");
        Console.WriteLine("\nВміст звіту:");
        Console.WriteLine(report);
    }
}