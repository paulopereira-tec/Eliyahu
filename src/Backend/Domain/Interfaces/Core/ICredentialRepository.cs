using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface ICredentialRepository : IRepository<Credential>
{
  Task<ICollection<Credential>> GetAllAsync();
  Task<Credential> GetAsync(Guid id);
}
