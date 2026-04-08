using AelitaAstroFinance.Models;
using System.Text.Json;

namespace AelitaAstroFinance.Services;

/// <summary>
/// Сервіс для отримання офіційних курсів валют та облікових цін банківських 
/// металів з API Національного банку України (НБУ).
/// </summary>
public class NbuExchangeService(HttpClient httpClient)
{
    // Списки валют та металів, які нас цікавлять
    private readonly string[] _currencies = { "USD", "EUR", "GBP", "AED",
        "SAR", "RON", "RSD", "NOK" };
    private readonly string[] _metals = { "XAU", "XAG", "XPT", "XPD" };

    /// <summary>
    /// Асинхронно отримує курси валют та облікові ціни банківських металів 
    /// з API Національного банку України.
    /// </summary>
    /// <returns>Список відфільтрованих курсів валют та металів</returns>
    /// <exception cref="HttpRequestException">Виникає в разі невдалого 
    /// HTTP-запиту</exception>
    public async Task<List<ExchangeRate>> GetRatesAsync()
    {
        // Формуємо URL для отримання всіх курсів у форматі JSON
        // Документація API НБУ: https://bank.gov.ua/ua/open-data/api-dev
        string url = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?json";

        // Виконуємо HTTP GET запит
        var response = await httpClient.GetAsync(url);
        // Перевіряємо, чи успішно виконано запит (статус 2xx)
        response.EnsureSuccessStatusCode();

        // Читаємо JSON-відповідь як рядок
        var json = await response.Content.ReadAsStringAsync();
        // Десеріалізуємо JSON у список об'єктів ExchangeRate
        var allRates = JsonSerializer.Deserialize<List<ExchangeRate>>(json) ??
            [];

        // Фільтруємо тільки потрібні валюти та банківські метали
        // Використовуємо spread-оператор для створення нового списку
        return [..allRates
            .Where(item => _currencies.Contains(item.AlphaCode) ||
            _metals.Contains(item.AlphaCode))];
    }
}