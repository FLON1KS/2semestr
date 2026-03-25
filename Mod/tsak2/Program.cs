using System;
using System.IO;

namespace task2
{
    public class MessagePublisher
    {
        public event Action<string> OnMessageSent;

        public void Send(string message)
        {
            OnMessageSent?.Invoke(message);
        }
    }
    public class FileLogger
    {
        private string _logFilePath = "logPD21.txt";

        public void LogMessage(string message)
        {
            string logEntry = $"[{DateTime.Now}] {message}";
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            Console.WriteLine($"[FileLogger] Повідомлення записано у файл: {logEntry}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger();
            publisher.OnMessageSent += logger.LogMessage;
            Console.WriteLine("Введіть 4 повідомлення:");

            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Рядок {i}: ");
                string input = Console.ReadLine();
                publisher.Send(input);
            }

            Console.WriteLine("\nОбробка завершена. Перевір файл logPD21.txt");
            Console.ReadLine();
        }   
    }
}