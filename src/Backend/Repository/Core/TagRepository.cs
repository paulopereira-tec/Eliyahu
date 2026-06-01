using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class TagRepository : RepositoryAbstract<Tag>, ITagRepository
{
  public Task<ICollection<Tag>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Tag> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
