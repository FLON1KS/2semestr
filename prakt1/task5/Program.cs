using System;

public class Logger
{
    // Поле-делегат Action
    public Action<string> LogHandler;

    public void Log(string message)
    {
        // Викликаємо, якщо не null (?.Invoke)
        LogHandler?.Invoke(message);
    }
}

class Program
{
    static void Main()
    {
        Logger logger = new Logger();

        // 1. Стандартний вивід у консоль
        logger.LogHandler = msg => Console.WriteLine($"[LOG]: {msg}");
        logger.Log("Система успішно запущена.");

        // 2. Зміна поведінки "на льоту" (вивід у верхньому регістрі)
        logger.LogHandler = msg => Console.WriteLine($"[UPPERCASE LOG]: {msg.ToUpper()}");
        logger.Log("Виявлено критичну помилку.");
    }
}