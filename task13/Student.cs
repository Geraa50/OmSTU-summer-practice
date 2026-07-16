using System.Text.Json.Serialization;

namespace task13;

/// <summary>Студент с набором оценок. Модель для сериализации в JSON.</summary>
public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Отчество необязательно: если оно не задано, при сериализации свойство
    // пропускается (демонстрация игнорирования null-значений).
    public string? MiddleName { get; set; }

    [JsonConverter(typeof(BirthDateJsonConverter))]
    public DateTime BirthDate { get; set; }

    public List<Subject> Grades { get; set; } = new();
}
