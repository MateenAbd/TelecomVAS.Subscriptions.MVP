namespace TelecomVAS.Web.Security;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "TelecomVAS";
    public string Audience { get; set; } = "TelecomVAS.Api";
    public string SigningKey { get; set; } = "dev-signing-key-temporary-now";
    public int LifetimeMinutes { get; set; } = 240;
    public string DevTokenApiKey { get; set; } = "dev-secret";
}