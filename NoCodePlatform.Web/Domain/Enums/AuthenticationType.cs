namespace NoCodePlatform.Web.Domain.Enums
{
    /// <summary>
    /// Kimlik doğrulama tipi enum
    /// </summary>
    public enum AuthenticationType
    {
        None = 1,
        ApiKey = 2,
        Bearer = 3,
        Basic = 4,
        OAuth2 = 5
    }
}

