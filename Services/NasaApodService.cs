using System.Text.Json;
// https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializer?view=net-10.0
using AelitaAstroFinance.Models;
using Microsoft.Extensions.Configuration;

namespace AelitaAstroFinance.Services;

/// <summary>
/// Сервіс для отримання даних з NASA Astronomy Picture of the Day (APOD) API.
/// Використовує HttpClient для виконання запитів та IConfiguration
/// для отримання API-ключа.
/// </summary>
public class NasaApodService(HttpClient httpClient,
    IConfiguration configuration)
{
    /// <summary>
    /// Асинхронно отримує зображення дня та пов'язані метадані з NASA APOD API.
    /// </summary>
    /// <returns>Об'єкт ApodData з інформацією про зображення</returns>
    /// <exception cref="Exception">Виникає, якщо API-ключ не налаштовано 
    /// або запит не вдався</exception>
    public async Task<ApodData> GetApodAsync()
    {
        // Отримуємо API-ключ з конфігурації (User Secrets)
        // https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration
        string? apiKey = configuration["NasaApiKey"];

        // Перевіряємо наявність та валідність ключа
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "DEMO_KEY")
        {
            throw new Exception("NASA API ключ не налаштовано. Додайте його " +
                "через Manage User Secrets.");
        }

        // Формуємо URL запиту з API-ключем
        string url = $"https://api.nasa.gov/planetary/apod?api_key={apiKey}";

        // Виконуємо HTTP GET запит
        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getasync
        var response = await httpClient.GetAsync(url);

        // Перевіряємо успішність відповіді (статус 2xx)
        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpresponsemessage.ensuresuccessstatuscode
        response.EnsureSuccessStatusCode();

        // Читаємо вміст відповіді як рядок
        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync
        var json = await response.Content.ReadAsStringAsync();

        // Десеріалізуємо JSON у об'єкт ApodData
        // https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializer.deserialize
        var apod = JsonSerializer.Deserialize<ApodData>(json);
        // https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/deserialization

        // Якщо десеріалізація не вдалася — кидаємо виняток
        return apod ?? throw new Exception("Не вдалося десеріалізувати дані " +
            "від NASA APOD");
    }
}