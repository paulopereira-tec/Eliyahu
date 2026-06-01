using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class MetadataRepository : RepositoryAbstract<Metadata>, IMetadataRepository
{
  public Task<ICollection<Metadata>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Metadata> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
