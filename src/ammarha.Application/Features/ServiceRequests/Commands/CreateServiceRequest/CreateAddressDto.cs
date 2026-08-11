namespace ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest
{
    public record CreateAddressDto(
        string Title,
        string AddressLine,
        string City,
        string Country,
        double? Latitude,
        double? Longitude,
        bool SaveAddress
    );
}
