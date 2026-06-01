using Domain.Abstractions;
using Domain.Enumerators;

namespace Domain.Entities.Core;

public partial class Metadata : EntityAbstract
{
  public EMetadataType MetadataType { get; set; }
  public string Value { get; set; }
  public bool IsDefault { get; set; }
  public bool Note { get; set; }
}

public partial class Metadata
{
  #region Relationships - Instances
  public Guid PersonId { get; set; }
  public Person PersonInstance { get; set; }

  public Guid? CategoryTagId { get; set; }
  public Tag CategoryTagInstance { get; set; }
  #endregion
}