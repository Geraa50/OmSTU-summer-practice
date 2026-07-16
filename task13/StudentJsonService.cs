using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13;

/// <summary>
/// Сериализует и десериализует <see cref="Student"/> в JSON и обратно,
/// а также сохраняет и загружает данные из файла. При десериализации
/// выполняется проверка корректности данных.
/// </summary>
public static class StudentJsonService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // Не экранировать кириллицу в \uXXXX — JSON остаётся читаемым.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Serialize(Student student) => JsonSerializer.Serialize(student, Options);

    public static Student Deserialize(string json)
    {
        Student student = JsonSerializer.Deserialize<Student>(json, Options)
            ?? throw new JsonException("Не удалось десериализовать студента: пустой результат.");

        Validate(student);
        return student;
    }

    public static void SaveToFile(Student student, string path) => File.WriteAllText(path, Serialize(student));

    public static Student LoadFromFile(string path) => Deserialize(File.ReadAllText(path));

    /// <summary>Проверяет, что десериализованные данные осмысленны.</summary>
    private static void Validate(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FirstName))
        {
            throw new JsonException("Имя студента не заполнено.");
        }

        if (string.IsNullOrWhiteSpace(student.LastName))
        {
            throw new JsonException("Фамилия студента не заполнена.");
        }

        if (student.BirthDate > DateTime.Now)
        {
            throw new JsonException("Дата рождения не может быть в будущем.");
        }

        foreach (Subject subject in student.Grades)
        {
            if (string.IsNullOrWhiteSpace(subject.Name))
            {
                throw new JsonException("У предмета отсутствует название.");
            }
        }
    }
}
