using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface IMetadataRepository : IRepository<Metadata>
{
  Task<ICollection<Metadata>> GetAllAsync();
  Task<Metadata> GetAsync(Guid id);
}
