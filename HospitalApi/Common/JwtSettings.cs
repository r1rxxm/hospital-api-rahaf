namespace HospitalApi.Common;

// Mirrors the "Jwt" section of appsettings.json (Key comes from user-secrets)
public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    // The secret used to sign tokens
    public string Key { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 60;
}