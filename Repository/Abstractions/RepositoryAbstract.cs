using Domain.Interfaces;

namespace Repository.Abstractions;

public abstract class RepositoryAbstract<T> : IRepository<T>
{
  public Task<ICollection<T>> AddAsync()
  {
    throw new NotImplementedException();
  }

  public Task<ICollection<T>> RemoveAsync(T entity)
  {
    throw new NotImplementedException();
  }

  public Task<ICollection<T>> UpdateAsync(T entity)
  {
    throw new NotImplementedException();
  }
}
