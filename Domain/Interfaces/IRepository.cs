namespace Domain.Interfaces;

public interface IRepository<T>
{
  Task<ICollection<T>> AddAsync();
  Task<ICollection<T>> UpdateAsync(T entity);
  Task<ICollection<T>> RemoveAsync(T entity);
}
