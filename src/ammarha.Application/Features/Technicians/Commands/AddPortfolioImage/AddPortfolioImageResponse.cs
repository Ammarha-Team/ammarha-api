namespace ammarha.Application.Features.Technicians.Commands.AddPortfolioImage
{
    public record AddPortfolioImageResponse(
    Guid Id,
    string ImageUrl,
    string? Title,
    string? Description
);
}
