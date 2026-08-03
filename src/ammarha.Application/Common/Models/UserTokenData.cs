namespace ammarha.Application.Common.Models
{
    public class UserTokenData
    {
        public string Id { get; init; }

        public string Email { get; init; } = default!;

        public IList<string> Roles { get; init; } = [];
    }
}
