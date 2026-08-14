using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Commands.AddPortfolioImage
{
    public record AddPortfolioImageCommand(FileDto Image) : IRequest<Result<AddPortfolioImageResponse>>;
}
