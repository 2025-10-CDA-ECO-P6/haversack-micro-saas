namespace Haversack.Presentation.Core.Http.Errors;

public static class ProblemTypes
{
    public const string DefaultBaseUri = "https://haversack.example/problems";

    public static string For(string code, string baseUri)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(baseUri);

        return $"{baseUri.TrimEnd('/')}/{code}";
    }
}
