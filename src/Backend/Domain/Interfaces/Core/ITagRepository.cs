using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface ITagRepository : IRepository<Tag>
{
  Task<ICollection<Tag>> GetAllAsync();
  Task<Tag> GetAsync(Guid id);
}
