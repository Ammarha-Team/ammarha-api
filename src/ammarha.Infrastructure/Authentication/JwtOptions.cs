namespace ammarha.Infrastructure.Authentication
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; init; } = default!;

        public string Audience { get; init; } = default!;

        public string SecretKey { get; init; } = default!;

        public int AccessTokenExpirationMinutes { get; init; }

        //public int RefreshTokenExpirationDays { get; init; }

        public string GoogleClientId { get; set; }
    }
}
