using Domain.Abstractions;
using Domain.Enumerators;

namespace Domain.Entities.Core;

public partial class Person : EntityAbstract
{
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public EPersonality Personality { get; set; }
  public EPersonType PersonType { get; set; }
}

public partial class Person
{
  #region Relationships - Instances
  public Guid CompanyId { get; set; }
  public Company CompanyInstance { get; set; }

  public Guid? ProfileId { get; set; }
  public Profile ProfileInstance { get; set; }
  #endregion

  #region Relationships - Collections
  public ICollection<Metadata> Metadata { get; set; }
  public ICollection<Credential> Credential { get; set; } 
  #endregion
}