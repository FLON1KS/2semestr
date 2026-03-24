using System;

class Program
{
    // Оголошуємо делегат
    public delegate void NotificationHandler(string message);

    // Методи для сповіщень
    static void SendEmail(string message) => Console.WriteLine($"Email sent: {message}");
    static void SendSMS(string message) => Console.WriteLine($"SMS sent: {message}");

    static void Main()
    {
        //  екземпляр і додаємо методи
        NotificationHandler handler = SendEmail;
        handler += SendSMS;

        // Викликаємо один раз — відпрацюють обидва
        handler("Ваше замовлення відправлено!");
    }
}