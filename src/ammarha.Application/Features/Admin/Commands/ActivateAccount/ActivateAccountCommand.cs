using ammarha.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Features.Admin.Commands.ActivateAccount
{
    public record ActivateAccountCommand(string UserId) : IRequest<Result<bool>>;
}
