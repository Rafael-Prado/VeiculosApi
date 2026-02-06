namespace VeiculosApi.Application.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "VeiculosApi";
    public string Audience { get; init; } = "VeiculosApi";
    public string SigningKey { get; init; } = "CHANGE_ME__MIN_32_CHARS_LONG________";
    public int ExpirationMinutes { get; init; } = 60;
}
