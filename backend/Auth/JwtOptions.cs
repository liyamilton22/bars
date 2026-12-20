namespace backend.Auth;

public class JwtOptions
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "bars";
    public string Audience { get; set; } = "bars-client";
    public int ExpiresMinutes { get; set; } = 60;
}