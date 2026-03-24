using System;

// 1. Видавець (Publisher)
public class Player
{
    // Подія передає два параметри: damage та currentHp
    public event Action<int, int> OnDamageTaken;

    public int HP { get; private set; } = 100;

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0; // Здоров'я не може бути менше 0

        Console.WriteLine($"\n--- Player отримує {damage} урону ---");

        // Сповіщаємо всі системи
        OnDamageTaken?.Invoke(damage, HP);
    }
}

// 2. Підписники (Subscribers)
public class UIHealthBar
{
    public void UpdateUI(int damage, int currentHp)
    {
        Console.WriteLine($"[UIHealthBar] Поточне HP гравця: {currentHp}");
    }
}

public class SoundSystem
{
    public void PlaySound(int damage, int currentHp)
    {
        Console.WriteLine("[SoundSystem] *Відтворюється звук отримання урону*");
        if (currentHp <= 20 && currentHp > 0)
        {
            Console.WriteLine("[SoundSystem] *Відтворюється звук КРИТИЧНОГО СТАНУ (серцебиття)*");
        }
    }
}

public class AchievementSystem
{
    // Прапорці, щоб не видавати досягнення двічі
    private bool _halfHealthAwarded = false;
    private bool _firstDeathAwarded = false;

    public void CheckAchievements(int damage, int currentHp)
    {
        if (currentHp <= 50 && !_halfHealthAwarded)
        {
            Console.WriteLine("[AchievementSystem] Розблоковано досягнення: 'Half Health'!");
            _halfHealthAwarded = true;
        }

        if (currentHp <= 0 && !_firstDeathAwarded)
        {
            Console.WriteLine("[AchievementSystem] Розблоковано досягнення: 'First Death'!");
            _firstDeathAwarded = true;
        }
    }
}

public class GameLogger
{
    public void LogDamage(int damage, int currentHp)
    {
        Console.WriteLine($"[GameLogger] LOG: Отримано {damage} урону. Залишок здоров'я: {currentHp}");
    }
}

// 3. Точка входу
class GameProgram
{
    static void Main()
    {
        // Створюємо гравця та системи
        var player = new Player();
        var ui = new UIHealthBar();
        var audio = new SoundSystem();
        var achievements = new AchievementSystem();
        var logger = new GameLogger();

        // Підписуємо системи на подію
        player.OnDamageTaken += ui.UpdateUI;
        player.OnDamageTaken += audio.PlaySound;
        player.OnDamageTaken += achievements.CheckAchievements;
        player.OnDamageTaken += logger.LogDamage;

        // Симулюємо ігровий процес
        player.TakeDamage(10); // Просто урон
        player.TakeDamage(45); // Падає нижче 50 (Half Health)
        player.TakeDamage(30); // Падає нижче 20 (Критичний стан)
        player.TakeDamage(50); // Смерть (First Death)
    }
}