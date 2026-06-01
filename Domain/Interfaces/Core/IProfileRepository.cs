using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface IProfileRepository : IRepository<Profile>
{
  Task<ICollection<Profile>> GetAllAsync();
  Task<Profile> GetAsync(Guid id);
}
