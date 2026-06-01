using Domain.Abstractions;

namespace Domain.Entities.Core;

public partial class Tag : EntityAbstract
{
  public string Name { get; set; }
  public bool HightLevel { get; set; }
  public bool IsActive { get; set; }
}

public partial class Tag
{
  #region Relationships - Instances
  public Guid CompanyId { get; set; }
  public Company CompanyInstance { get; set; }

  public Guid TagFatherId { get; set; }
  public Tag TagFather { get; set; }
  #endregion

  #region Relationships - Collections
  public ICollection<Metadata> Metadatas { get; set; }
  #endregion
}
