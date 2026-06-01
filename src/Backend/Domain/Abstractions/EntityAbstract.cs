namespace Domain.Abstractions;

public abstract class EntityAbstract
{
  public Guid Id { get; set; }
  public DateTime Created { get; set; }
  public DateTime Updated { get; set; }
  public DateTime Deleted { get; set; }
}
