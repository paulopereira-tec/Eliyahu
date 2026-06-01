using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class ProfileRepository : RepositoryAbstract<Profile>, IProfileRepository
{
  public Task<ICollection<Profile>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Profile> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
