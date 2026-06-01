using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface IPreferenceRepository : IRepository<Preference>
{
  Task<ICollection<Preference>> GetAllAsync();
  Task<Preference> GetAsync(Guid id);
}
