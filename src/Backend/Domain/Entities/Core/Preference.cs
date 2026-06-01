using Domain.Abstractions;
using Domain.Enumerators;

namespace Domain.Entities.Core;

public partial class Preference : EntityAbstract
{
  public string TitleForCompanies { get; set; }
  public string TitleForUsers { get; set; }
  public bool TwoFactorIsEnabled { get; set; }
  public EPreferredLoginMethod PreferredLoginMethod { get; set; }
}

public partial class Preference
{
  #region Relationships - Instances
  public Guid CompanyId { get; set; }
  public Company CompanyInstance { get; set; }
  #endregion
}