using System.Reflection;
using task07;

namespace task07tests;

public class AttributeReflectionTests
{
    [Fact]
    public void Class_HasDisplayNameAttribute()
    {
        var type = typeof(SampleClass);
        var attribute = type.GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal("Пример класса", attribute!.DisplayName);
    }

    [Fact]
    public void Method_HasDisplayNameAttribute()
    {
        var method = typeof(SampleClass).GetMethod("TestMethod");
        var attribute = method?.GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal("Тестовый метод", attribute!.DisplayName);
    }

    [Fact]
    public void Property_HasDisplayNameAttribute()
    {
        var property = typeof(SampleClass).GetProperty("Number");
        var attribute = property?.GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal("Числовое свойство", attribute!.DisplayName);
    }

    [Fact]
    public void Class_HasVersionAttribute()
    {
        var type = typeof(SampleClass);
        var attribute = type.GetCustomAttribute<VersionAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal(1, attribute!.Major);
        Assert.Equal(0, attribute.Minor);
    }

    [Fact]
    public void Describe_ContainsAllDisplayMetadata()
    {
        var text = ReflectionHelper.Describe(typeof(SampleClass));

        Assert.Contains("Пример класса", text);
        Assert.Contains("1.0", text);
        Assert.Contains("Тестовый метод", text);
        Assert.Contains("Числовое свойство", text);
    }

    [Fact]
    public void PrintTypeInfo_WritesToProvidedWriter()
    {
        using var writer = new StringWriter();

        ReflectionHelper.PrintTypeInfo(typeof(SampleClass), writer);

        Assert.Contains("Пример класса", writer.ToString());
    }
}
