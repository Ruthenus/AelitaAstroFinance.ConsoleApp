using System.Text.Json.Serialization;

namespace AelitaAstroFinance.Models;

/// <summary>
/// Модель даних для одного запису курсу валюти або облікової ціни 
/// банківського металу, отриманого з API Національного банку України.
/// </summary>
public class ExchangeRate
{
    /// <summary>
    /// Числовий код валюти або металу згідно з ISO 4217.
    /// Використовується для визначення дорогоцінних металів.
    /// </summary>
    [JsonPropertyName("r030")]
    public int NumericCode { get; set; }

    /// <summary>
    /// Назва валюти або металу українською мовою.
    /// </summary>
    [JsonPropertyName("txt")]
    public string NameUkr { get; set; } = string.Empty;

    /// <summary>
    /// Офіційний курс НБУ на вказану дату.
    /// </summary>
    [JsonPropertyName("rate")]
    public decimal Rate { get; set; }

    /// <summary>
    /// Літерний код валюти або металу згідно з ISO 4217.
    /// </summary>
    [JsonPropertyName("cc")]
    public string AlphaCode { get; set; } = string.Empty;

    /// <summary>
    /// Дата обміну у форматі DD.MM.YYYY.
    /// </summary>
    [JsonPropertyName("exchangedate")]
    public string ExchangeDate { get; set; } = string.Empty;

    /// <summary>
    /// Властивість, яка визначає, чи є даний запис банківським металом 
    /// (золото, срібло, платина, паладій).
    /// </summary>
    public bool IsPreciousMetal =>
        new[] { 959, 961, 962, 964 }.Contains(NumericCode);

    /// <summary>
    /// Повертає відформатований рядок для відображення курсу.
    /// </summary>
    public string Display()
    {
        if (IsPreciousMetal)
        {
            // Для дорогоцінних металів — курс за 1 тройську унцію
            return $"{NameUkr} {AlphaCode}, 1 тр.у.: {Rate:F2} ₴";
        }
        else
        {
            // Для звичайних валют — курс за 1 одиницю валюти
            return $"{NameUkr} {AlphaCode}: {Rate:F3} ₴";
        }
    }
}