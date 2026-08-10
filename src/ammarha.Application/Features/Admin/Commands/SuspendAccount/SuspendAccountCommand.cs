using ammarha.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Features.Admin.Commands.SuspendAccount
{
    public record SuspendAccountCommand(string UserId) : IRequest<Result<bool>>;
}
