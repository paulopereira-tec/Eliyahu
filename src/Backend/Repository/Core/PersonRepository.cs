using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class PersonRepository : RepositoryAbstract<Person>, IPersonRepository
{
  public Task<ICollection<Person>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Person> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
