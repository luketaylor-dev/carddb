namespace CardDb.API.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "CardDb";
    public string Audience { get; set; } = "CardDb";
    public string SigningKey { get; set; } = "replace-this-dev-key";
    public int ExpiryMinutes { get; set; } = 60;
}
