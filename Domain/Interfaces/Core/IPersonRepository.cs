using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface IPersonRepository : IRepository<Person>
{
  Task<ICollection<Person>> GetAllAsync();
  Task<Person> GetAsync(Guid id);
}
