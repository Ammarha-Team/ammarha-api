using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Professions.Queries.GetAllProfessions
{
    public record GetAllProfessionsQuery : IRequest<Result<List<ProfessionDto>>>
    {
    }
}
