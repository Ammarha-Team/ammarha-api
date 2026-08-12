namespace ammarha.Application.Features.Admin.Queries.GetAllClients
{
    public class ClientListItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string? Location { get; set; }
        public string? PhoneNumber { get; set; }
        public int ServiceRequestsCount { get; set; }
        public string AccountStatus { get; set; } = string.Empty;
    }
}
