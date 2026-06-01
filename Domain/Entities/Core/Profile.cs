using Domain.Abstractions;

namespace Domain.Entities.Core;

public partial class Profile: EntityAbstract
{
  public string Name { get; set; }
  public string Description { get; set; }
  public bool IsActive { get; set; }
}

public partial class Profile
{
  #region Relationships - Instances
  public Guid CompanyId { get; set; }
  public Company CompanyInstance { get; set; }
  #endregion

  #region Relationships - Collections
  public ICollection<Person> Users { get; set; }
  #endregion
}