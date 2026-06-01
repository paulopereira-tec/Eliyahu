using Business.Interfaces.Wrapper;
using Domain.Interfaces.Core;

namespace Api.Resources.Wrappers;

public partial class RepositoryWrapper : IRepositoryWraper
{
  public ICompanyRepository Company { get; set; }
  public ICredentialRepository Credential { get; set; }
  public IMetadataRepository Metadata { get; set; }
  public IPersonRepository Person { get; set; }
  public IPreferenceRepository Preference { get; set; }
  public IProfileRepository Profile { get; set; }
  public ITagRepository Tag { get; set; }
}
