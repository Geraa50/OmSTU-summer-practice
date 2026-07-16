using System.Text.Json;
using task13;

namespace task13tests;

public class StudentJsonServiceTests
{
    private static Student SampleStudent() => new()
    {
        FirstName = "Георгий",
        LastName = "Захарченко",
        BirthDate = new DateTime(2006, 5, 5),
        Grades = new List<Subject>
        {
            new() { Name = "Математический анализ", Grade = 90 },
            new() { Name = "Программирование", Grade = 95 },
        },
    };

    [Fact]
    public void Serialize_ContainsData_AndFormatsDate()
    {
        string json = StudentJsonService.Serialize(SampleStudent());

        Assert.Contains("Георгий", json);
        Assert.Contains("2006-05-05", json);
    }

    [Fact]
    public void Serialize_OmitsNullMiddleName()
    {
        // MiddleName не задан (null) — свойства не должно быть в JSON.
        string json = StudentJsonService.Serialize(SampleStudent());

        Assert.DoesNotContain("MiddleName", json);
    }

    [Fact]
    public void Serialize_IncludesMiddleName_WhenPresent()
    {
        Student student = SampleStudent();
        student.MiddleName = "Владимирович";

        string json = StudentJsonService.Serialize(student);

        Assert.Contains("Владимирович", json);
    }

    [Fact]
    public void Deserialize_RestoresObject()
    {
        string json = StudentJsonService.Serialize(SampleStudent());

        Student restored = StudentJsonService.Deserialize(json);

        Assert.Equal("Георгий", restored.FirstName);
        Assert.Equal(new DateTime(2006, 5, 5), restored.BirthDate);
        Assert.Equal(2, restored.Grades.Count);
        Assert.Equal("Математический анализ", restored.Grades[0].Name);
    }

    [Fact]
    public void SerializeThenDeserialize_RoundTrips()
    {
        Student original = SampleStudent();

        Student restored = StudentJsonService.Deserialize(StudentJsonService.Serialize(original));

        Assert.Equal(original.LastName, restored.LastName);
        Assert.Equal(original.Grades[1].Grade, restored.Grades[1].Grade);
    }

    [Fact]
    public void SaveToFile_AndLoadFromFile_RoundTrips()
    {
        string path = Path.Combine(Path.GetTempPath(), $"student_{Guid.NewGuid():N}.json");
        try
        {
            StudentJsonService.SaveToFile(SampleStudent(), path);

            Assert.True(File.Exists(path));
            Student loaded = StudentJsonService.LoadFromFile(path);
            Assert.Equal("Захарченко", loaded.LastName);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public void Deserialize_InvalidData_Throws()
    {
        // Пустое имя не проходит проверку корректности.
        string json = "{\"FirstName\":\"\",\"LastName\":\"Doe\",\"BirthDate\":\"2000-01-01\",\"Grades\":[]}";

        Assert.Throws<JsonException>(() => StudentJsonService.Deserialize(json));
    }
}
