using Domain.Entities.Core;

namespace Domain.Interfaces.Core;

public interface ICompanyRepository : IRepository<Company>
{
  Task<ICollection<Company>> GetAllAsync();
  Task<Company> GetAsync(Guid id);
}
