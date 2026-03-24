using System;

class Program
{
    public delegate bool Validator(string text);

    // Метод повертає лямбда-вираз, який "запам'ятовує" minLength (Замикання / Closure)
    static Validator GetValidator(int minLength)
    {
        return text => text != null && text.Length >= minLength;
    }

    static void Main()
    {
        // Створюємо два різні валідатори
        Validator passwordValidator = GetValidator(8);
        Validator loginValidator = GetValidator(3);

        string userLogin = "admin";
        string userPassword = "123"; // Занадто короткий

        Console.WriteLine($"Логін '{userLogin}' валідний? {loginValidator(userLogin)}");
        Console.WriteLine($"Пароль '{userPassword}' валідний? {passwordValidator(userPassword)}");

        string goodPassword = "SuperSecretPassword123!";
        Console.WriteLine($"Пароль '{goodPassword}' валідний? {passwordValidator(goodPassword)}");
    }
}