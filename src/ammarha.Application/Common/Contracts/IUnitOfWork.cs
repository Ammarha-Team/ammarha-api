namespace ammarha.Application.Common.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        ITechnicianRepository TechnicianRepository { get; }
        IProfessionRepository ProfessionRepository { get; }

        Task SaveAsync();
    }
}
