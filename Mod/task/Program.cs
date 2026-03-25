using System;
using System.IO;
namespace task1
{
    internal class Program
    {
        public delegate string TextOperation(string text);
        static string ToUpperCase(string text)
        {
            return "[РЕГІСТР UPPERCASE]:\n" + text.ToUpper();
        }

        static string CountCharacters(string text)
        {
            int count = text.Length;
            return $"[СИМВОЛИ]: Загальна кількість символів = {text.Length}";
        }
        static string CountWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return $"[СЛОВА]: Загальна кількість слів = {words.Length}";
        }
        static void ProcessFile(string inputFilePath, string outputFilePath, TextOperation operation)
        {
            try
            {
                string text = File.ReadAllText(inputFilePath);
                string result = operation(text);
                File.AppendAllText(outputFilePath, result + "\n\n");
                Console.WriteLine($"Результат операції записано у файл: {outputFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
        static void Main(string[] args)
        {
            string inputFilePath = "textPD21.txt";
            string outputFilePath = "resultPD21.txt";

            if (!File.Exists(inputFilePath))
            {
                Console.WriteLine($"Файл {inputFilePath} не знайдено. Створюємо тестовий...");
                File.WriteAllText(inputFilePath, "Тестовий рядок для модульної");
            }

           File.WriteAllText(outputFilePath, ""); 

            ProcessFile(inputFilePath, outputFilePath, ToUpperCase);
            ProcessFile(inputFilePath, outputFilePath, CountCharacters);
            ProcessFile(inputFilePath, outputFilePath, CountWords);
            Console.WriteLine("Обробка файлу завершена.");
        }
    }
}
