namespace DNP.ThisIsAMainService.Infrastructures.OpenApi;
public sealed class OpenApiOptions
{
    public bool Enabled { get; set; }

    public string Path { get; set; } = string.Empty;
}