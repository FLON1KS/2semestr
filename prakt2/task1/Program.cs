using System;

// 1. Видавець (Publisher)
public class TemperatureSensor
{
    // Оголошуємо подію за допомогою вбудованого делегата Action<double>
    public event Action<double> OnTemperatureChanged;

    private double _currentTemperature;

    public void SetTemperature(double newTemperature)
    {
        _currentTemperature = newTemperature;
        Console.WriteLine($"\n--- Сенсор фіксує зміну температури: {_currentTemperature}°C ---");

        // Викликаємо подію, якщо є хоча б один підписник
        OnTemperatureChanged?.Invoke(_currentTemperature);
    }
}

// 2. Підписники (Subscribers)
public class Display
{
    public void ShowTemperature(double temperature)
    {
        Console.WriteLine($"[Display] Поточна температура: {temperature}°C");
    }
}

public class AirConditioner
{
    public void ReactToTemperature(double temperature)
    {
        if (temperature < 17)
            Console.WriteLine("[AirConditioner] Увімкнути обігрів.");
        else if (temperature >= 17 && temperature <= 25)
            Console.WriteLine("[AirConditioner] Кондиціонер вимкнений.");
        else
            Console.WriteLine("[AirConditioner] Увімкнути охолодження.");
    }
}

public class SecuritySystem
{
    public void CheckSafety(double temperature)
    {
        if (temperature > 40)
            Console.WriteLine("!!! [SecuritySystem] ПОВІДОМЛЕННЯ ПРО ПЕРЕГРІВ !!!");
        else if (temperature < 5)
            Console.WriteLine("!!! [SecuritySystem] ПОПЕРЕДЖЕННЯ ПРО РИЗИК ЗАМЕРЗАННЯ СИСТЕМ !!!");
    }
}

// 3. Точка входу
class Program
{
    static void Main()
    {
        // Створюємо об'єкти
        var sensor = new TemperatureSensor();
        var display = new Display();
        var ac = new AirConditioner();
        var security = new SecuritySystem();

        // Підписуємо системи на подію
        sensor.OnTemperatureChanged += display.ShowTemperature;
        sensor.OnTemperatureChanged += ac.ReactToTemperature;
        sensor.OnTemperatureChanged += security.CheckSafety;

        // Тестуємо різні температури
        sensor.SetTemperature(20); // Норма
        sensor.SetTemperature(10); // Холодно
        sensor.SetTemperature(30); // Жарко
        sensor.SetTemperature(45); // Критична спека
        sensor.SetTemperature(2);  // Критичний холод
    }
}