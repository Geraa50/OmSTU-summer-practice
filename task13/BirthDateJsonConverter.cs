using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13;

/// <summary>
/// Кастомный конвертер даты: читает и пишет <see cref="DateTime"/>
/// в формате yyyy-MM-dd вместо стандартного представления.
/// </summary>
public sealed class BirthDateJsonConverter : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-dd";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? text = reader.GetString();
        if (text is null || !DateTime.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            throw new JsonException($"Неверный формат даты рождения, ожидается {Format}.");
        }

        return date;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
