using Domain.Interfaces.Core;

namespace Business.Interfaces.Wrapper;

public partial interface IRepositoryWraper
{
  ICompanyRepository Company { get; }
  ICredentialRepository Credential { get; }
  IMetadataRepository Metadata { get; }
  IPersonRepository Person { get; }
  IPreferenceRepository Preference { get; }
  IProfileRepository Profile { get; }
  ITagRepository Tag { get; }
}
