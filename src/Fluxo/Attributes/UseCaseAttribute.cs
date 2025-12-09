namespace Fluxo;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UseCaseAttribute : Attribute
{
    public string? Route { get; init; }
    public string HttpMethod { get; init; } = "POST";
}
