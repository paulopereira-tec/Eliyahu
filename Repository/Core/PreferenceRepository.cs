using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class PreferenceRepository : RepositoryAbstract<Preference>, IPreferenceRepository
{
  public Task<ICollection<Preference>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Preference> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
