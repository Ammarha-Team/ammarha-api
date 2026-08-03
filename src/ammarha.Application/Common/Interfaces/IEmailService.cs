using ammarha.Application.Common.Models;

namespace ammarha.Application.Common.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendAsync(Email email);
    }
}
