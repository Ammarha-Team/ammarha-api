namespace ammarha.Infrastructure.SignalR
{
    public static class UserPresence
    {
        public static Dictionary<string, HashSet<string>> OnlineUsers { get; } = new();
    }
}
