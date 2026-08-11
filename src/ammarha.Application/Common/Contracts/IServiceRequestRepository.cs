using ammarha.Application.Features.Admin.Queries.GetAllServiceRequests;
using ammarha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Common.Contracts
{
    public interface IServiceRequestRepository : IRepository<ServiceRequest>
    {
        Task<int> GetAdminRequestsCountAsync();

        Task<List<AdminServiceRequestDto>> GetAdminRequestsAsync(int pageNumber,int pageSize);
    }
}
