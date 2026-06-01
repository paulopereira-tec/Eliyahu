using Business.Interfaces;
using Business.Interfaces.Wrapper;

namespace Business.Abstractions;

public abstract class FeatureAbstract
{
  protected IRepositoryWraper Repositories { get; private set; }
  protected ISystemProvider SystemProvider { get; private set; }

  protected FeatureAbstract(ISystemProvider systemProvider, IRepositoryWraper repositories)
  {
    SystemProvider = systemProvider;
    Repositories = repositories;
  }

  protected FeatureAbstract(ISystemProvider systemProvider)
  {
    SystemProvider = systemProvider;
  }
}
