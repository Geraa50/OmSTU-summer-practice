using System.Reflection;
using task07;
using task09;

namespace task09tests;

public class MetadataInspectorTests
{
    private static Assembly Task07Assembly => typeof(SampleClass).Assembly;

    [Fact]
    public void Describe_ListsClassesOfAssembly()
    {
        string text = MetadataInspector.Describe(Task07Assembly);

        Assert.Contains("Класс: task07.SampleClass", text);
    }

    [Fact]
    public void Describe_ListsCustomAttributesOnClass()
    {
        string text = MetadataInspector.Describe(Task07Assembly);

        Assert.Contains("DisplayNameAttribute", text);
        Assert.Contains("VersionAttribute", text);
    }

    [Fact]
    public void Describe_ListsMethods()
    {
        string text = MetadataInspector.Describe(Task07Assembly);

        Assert.Contains("TestMethod", text);
    }

    [Fact]
    public void Describe_ListsConstructorParametersWithTypes()
    {
        // У DisplayNameAttribute конструктор принимает string displayName —
        // проверяем, что попали и имя параметра, и его тип.
        string text = MetadataInspector.Describe(Task07Assembly);

        Assert.Contains("String displayName", text);
    }

    [Fact]
    public void Describe_LoadsAssemblyFromFilePath()
    {
        string path = Task07Assembly.Location;

        string text = MetadataInspector.Describe(path);

        Assert.Contains("SampleClass", text);
    }
}
