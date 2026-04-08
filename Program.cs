using AelitaAstroFinance.Models;
using AelitaAstroFinance.Services;
using Microsoft.Extensions.Configuration;
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.configuration
using System.Diagnostics;  // Stopwatch
using System.Threading.Tasks;

namespace AelitaAstroFinance;
// https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/


internal class Program
{
    /// <summary>
    /// Точка входу в консольний додаток AelitaAstroFinance.
    /// Виконує періодичний аналіз даних з двох зовнішніх API:
    /// Національного банку України та NASA Astronomy Picture of the Day (APOD).
    /// </summary>
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== AelitaAstroFinance ===\n");
        Console.WriteLine("Аналіз курсів НБУ та зображення дня NASA APOD\n");

        // Налаштування конфігурації через User Secrets
        // https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration#user-secrets
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()  // зчитуємо секретні ключі
            .Build();

        // Створюємо HttpClient з обмеженим часом очікування запиту
        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient
        var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Ініціалізація сервісів
        var nbuService = new NbuExchangeService(httpClient);
        var nasaService = new NasaApodService(httpClient, configuration);

        // Налаштування інтервалу оновлення
        const int defaultIntervalSeconds = 60; // 60 секунд за замовчуванням
        Console.Write($"Введіть інтервал оновлення в секундах " +
            $"(за замовчуванням {defaultIntervalSeconds}): ");

        if (!int.TryParse(Console.ReadLine(), out int intervalSeconds) ||
            intervalSeconds < 10)
        {
            intervalSeconds = defaultIntervalSeconds;
        }

        TimeSpan refreshInterval = TimeSpan.FromSeconds(intervalSeconds);
        Console.WriteLine($"Інтервал автоматичного оновлення: " +
            $"{intervalSeconds} секунд.");
        Console.WriteLine("Натисніть 'Q' для завершення програми.\n");

        // Головний цикл програми з автоматичним періодичним оновленням даних.
        // Реалізує вимогу завдання: "Налаштувати інтервали оновлення,
        // щоб періодично отримувати нові дані з API".
        while (true)
        {
            // Виконуємо один цикл аналізу (паралельні запити до API)
            await PerformAnalysisAsync(nbuService, nasaService);

            Console.WriteLine($"\nНаступне автоматичне оновлення через " +
                $"{intervalSeconds} секунд...");

            // Задача, яка завершується після закінчення інтервалу оновлення
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay
            var delayTask = Task.Delay(refreshInterval);

            // Задача, яка чекає натискання будь-якої клавіші користувачем
            // Виконується в окремому потоці, щоб не блокувати основний
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.run
            var keyTask = Task.Run(() => Console.ReadKey(true));

            // Очікуємо завершення першої з двох задач (delayTask або keyTask)
            // Це дозволяє користувачу достроково вийти з паузи
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenany
            var completedTask = await Task.WhenAny(delayTask, keyTask);

            // Перевіряємо, яка саме задача завершилася
            if (completedTask == keyTask)
            {
                // Отримуємо інформацію про натиснуту клавішу
                var pressedKey = ((Task<ConsoleKeyInfo>)keyTask).Result.Key;

                // Якщо користувач натиснув 'Q' — завершуємо роботу програми
                if (pressedKey == ConsoleKey.Q)
                {
                    Console.WriteLine("\nРоботу програми завершено за " +
                        "запитом користувача.");
                    break;
                }
            }

            // Якщо завершилася delayTask — цикл продовжується автоматично
            // (дані будуть оновлені на наступній ітерації)
        }
    }


    /// <summary>
    /// Виконує асинхронний аналіз даних з двох незалежних API.
    /// Якщо один з API повертає помилку — другий продовжує працювати.
    /// </summary>
    /// <param name="nbuService">Сервіс для отримання курсів НБУ</param>
    /// <param name="nasaService">Сервіс для отримання зображення дня NASA</param>
    private static async Task PerformAnalysisAsync(
        NbuExchangeService nbuService, NasaApodService nasaService)
    {
        // Вимірювання загального часу виконання
        // https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch
        var totalSw = Stopwatch.StartNew();

        // Паралельне виконання запитів до обох API
        // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenall
        var ratesTask = nbuService.GetRatesAsync();
        var apodTask = nasaService.GetApodAsync();

        List<ExchangeRate> rates = [];
        ApodData? apod = null;

        try
        {
            // Виконуємо обидва запити паралельно
            await Task.WhenAll(ratesTask, apodTask);

            // Отримуємо результати (якщо задача завершилася успішно)
            rates = await ratesTask;
            apod = await apodTask;
        }
        catch
        {
            // Якщо одна з задач впала — обробляємо кожну окремо,
            // щоб друга могла завершитися успішно
            if (ratesTask.IsCompletedSuccessfully)
                rates = await ratesTask;

            if (apodTask.IsCompletedSuccessfully)
                apod = await apodTask;
        }
        finally
        {
            // Обробка помилок для кожної задачі окремо
            if (ratesTask.IsFaulted)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Помилка отримання даних від НБУ: " +
                    $"{ratesTask.Exception?.GetBaseException().Message}");
                Console.ResetColor();
            }
            else if (ratesTask.IsCompletedSuccessfully)
            {
                Console.WriteLine("✅ Дані від НБУ успішно отримані");
            }

            if (apodTask.IsFaulted)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Помилка отримання даних від NASA: " +
                    $"{apodTask.Exception?.GetBaseException().Message}");
                Console.ResetColor();
            }
            else if (apodTask.IsCompletedSuccessfully)
            {
                Console.WriteLine("✅ Дані від NASA APOD успішно отримані");
            }
        }

        totalSw.Stop(); // з паралельним виконанням менше, ніж з послідовним!

        // Виводимо звіт незалежно від того, які дані вдалося отримати
        PrintReport(rates, apod, totalSw.Elapsed);
    }


    /// <summary>
    /// Формує та виводить у консоль детальний звіт за отриманими даними.
    /// </summary>
    /// <param name="rates">Список курсів валют та металів</param>
    /// <param name="apod">Дані зображення дня NASA</param>
    /// <param name="totalTime">Загальний час виконання запиту</param>
    private static void PrintReport(List<ExchangeRate> rates, ApodData? apod,
        TimeSpan totalTime)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\nЗвіт станом на: " +
            $"{DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        Console.ResetColor();
        Console.WriteLine(new string('=', 75));

        // Блок курсів НБУ
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("КУРСИ ВАЛЮТ ТА ОБЛІКОВІ ЦІНИ БАНКІВСЬКИХ МЕТАЛІВ " +
            "(НБУ):");
        Console.ResetColor();

        if (rates.Count > 0)
        {
            foreach (var rate in rates)
            {
                Console.WriteLine($"  • {rate.Display()}");
            }
        }
        else
        {
            Console.WriteLine("  Дані від НБУ недоступні.");
        }

        // Аналіз курсів (тільки якщо є дані)
        if (rates.Count > 0)
        {
            Console.WriteLine("\n" + new string('-', 70));
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("АНАЛІЗ КУРСІВ ВАЛЮТ:");
            Console.ResetColor();

            var currencies = rates.Where(r => !r.IsPreciousMetal).ToList();
            if (currencies.Count > 0)
            {
                var max = currencies.MaxBy(r => r.Rate);
                var min = currencies.MinBy(r => r.Rate);
                var avg = currencies.Average(r => r.Rate);

                Console.WriteLine($"  Найвищий курс   : {max?.NameUkr} " +
                    $"{max?.AlphaCode}: {max?.Rate:F3} ₴");
                Console.WriteLine($"  Найнижчий курс  : {min?.NameUkr} " +
                    $"{min?.AlphaCode}: {min?.Rate:F3} ₴");
                Console.WriteLine($"  Середній курс   : {avg:F3} ₴");
            }
        }

        // Блок NASA APOD
        Console.WriteLine("\n" + new string('-', 70));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("ЗОБРАЖЕННЯ ДНЯ (NASA APOD):");
        Console.ResetColor();

        if (apod != null)
        {
            Console.WriteLine($"  Заголовок : {apod.Title}");
            Console.WriteLine($"  Дата      : {apod.Date}");
            Console.WriteLine($"  Автор     : {apod.Copyright ?? "Невідомий"}");

            // Розділяємо текст на слова для підрахунку
            // https://learn.microsoft.com/en-us/dotnet/api/system.string.split
            var words = apod.Explanation.Split([' ', '\n', '\r'],
                StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"  Опис містить {words} слів " +
                $"({apod.Explanation.Length} символів)");
            Console.WriteLine($"  Посилання : {apod.Url}");
        }
        else
        {
            Console.WriteLine("  Дані від NASA APOD недоступні.");
        }

        Console.WriteLine($"\nЗагальний час виконання: " +
            $"{totalTime.TotalMilliseconds:F0} мс");
        Console.WriteLine(new string('=', 75));
    }
}