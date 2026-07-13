using Xunit;
using task05;

namespace task05tests;

public class TestClass
{
    public int PublicField;

    // Приватное поле нужно, чтобы проверить, что анализатор находит его через рефлексию.
    // Напрямую в коде оно не читается, поэтому предупреждение CS0169 подавляем осознанно.
#pragma warning disable CS0169
    private string? _privateField;
#pragma warning restore CS0169

    public int Property { get; set; }

    public void Method() { }
}

[Serializable]
public class AttributedClass { }

public class ClassAnalyzerTests
{
    [Fact]
    public void GetPublicMethods_ReturnsCorrectMethods()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var methods = analyzer.GetPublicMethods();

        Assert.Contains("Method", methods);
    }

    [Fact]
    public void GetAllFields_IncludesPrivateFields()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var fields = analyzer.GetAllFields();

        Assert.Contains("_privateField", fields);
    }

    [Fact]
    public void GetProperties_ReturnsPropertyName()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var props = analyzer.GetProperties();

        Assert.Contains("Property", props);
    }

    [Fact]
    public void GetMethodParams_ReturnsEmptyForParameterlessMethod()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var paramNames = analyzer.GetMethodParams("Method");

        Assert.Empty(paramNames);
    }

    [Fact]
    public void HasAttribute_ReturnsTrueForAttributedClass()
    {
        var analyzer = new ClassAnalyzer(typeof(AttributedClass));

        Assert.True(analyzer.HasAttribute<SerializableAttribute>());
    }
}
