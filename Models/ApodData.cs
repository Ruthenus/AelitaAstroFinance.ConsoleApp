using System.Text.Json.Serialization;

namespace AelitaAstroFinance.Models;

/// <summary>
/// Модель даних для відповіді NASA Astronomy Picture of the Day (APOD) API.
/// Представляє інформацію про астрономічне зображення або відео дня.
/// </summary>
/// <remarks>
/// Документація NASA APOD API: https://api.nasa.gov/#apod
/// </remarks>
public class ApodData
{
    /// <summary>
    /// Автор зображення або відео (може бути null).
    /// </summary>
    [JsonPropertyName("copyright")]
    // https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonpropertynameattribute
    public string? Copyright { get; set; }

    /// <summary>
    /// Дата публікації у форматі YYYY-MM-DD.
    /// </summary>
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    /// <summary>
    /// Короткий астрономічний опис.
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; } = string.Empty;

    /// <summary>
    /// Посилання на зображення у високій роздільній здатності (HD).
    /// Може бути null, якщо HD-версія недоступна.
    /// </summary>
    [JsonPropertyName("hdurl")]
    public string? HdUrl { get; set; }

    /// <summary>
    /// Тип медіа: "image" або "video".
    /// </summary>
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = string.Empty;

    /// <summary>
    /// Заголовок (назва) зображення або відео.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// основне посилання, яке слід показати.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}