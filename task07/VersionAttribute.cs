namespace task07;

/// <summary>
/// Пользовательский атрибут, задающий версию класса в формате Major.Minor.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class VersionAttribute : Attribute
{
    public int Major { get; }
    public int Minor { get; }

    public VersionAttribute(int major, int minor)
    {
        Major = major;
        Minor = minor;
    }

    public override string ToString() => $"{Major}.{Minor}";
}
