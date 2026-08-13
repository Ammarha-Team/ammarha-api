using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.User.Commands.UploadProfilePicture
{
    public record UploadProfilePictureCommand(FileDto ProfilePicture) : IRequest<Result<string>>;
}
