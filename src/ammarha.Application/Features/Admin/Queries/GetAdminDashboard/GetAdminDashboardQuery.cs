using ammarha.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Features.Admin.Queries.GetAdminDashboard
{
    public record GetAdminDashboardQuery : IRequest<Result<AdminDashboardDto>>;
}
