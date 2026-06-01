using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class CredentialRepository : RepositoryAbstract<Credential>, ICredentialRepository
{
  public Task<ICollection<Credential>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Credential> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
