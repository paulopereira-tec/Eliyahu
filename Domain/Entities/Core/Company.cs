using Domain.Abstractions;

namespace Domain.Entities.Core;

public partial class Company : EntityAbstract
{
  public string Name { get; set; }
  public string FantasyName { get; set; }
}

public partial class Company
{
  #region Relationships - Collections
  public ICollection<Preference> Preferences { get; set; }
  public ICollection<Person> People { get; set; }
  public ICollection<Tag> Tags { get; set; }
  public ICollection<Profile> Profiles { get; set; }
  #endregion
}