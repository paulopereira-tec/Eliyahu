using Domain.Entities.Core;
using Domain.Interfaces.Core;
using Repository.Abstractions;

namespace Repository.Core;

public class CompanyRepository : RepositoryAbstract<Company>, ICompanyRepository
{
  public Task<ICollection<Company>> GetAllAsync()
  {
    throw new NotImplementedException();
  }

  public Task<Company> GetAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}
