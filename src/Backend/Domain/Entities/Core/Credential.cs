using Domain.Abstractions;

namespace Domain.Entities.Core;

public partial class Credential: EntityAbstract
{
  public string Login { get; set; }
  public string PasswordHash { get; set; }
}

public partial class Credential
{
  #region Relationship - Instances
  public Guid PersonId { get; set; }
  public Person PersonInstance { get; set; }
  #endregion
}
