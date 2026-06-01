using Business.Interfaces;

namespace Api.Resources;

public class ServiceProvider : ISystemProvider
{
  public HttpContext? HttpContext { get; private set; }

  public IConfiguration SystemConfiguration { get; private set; }

  public ServiceProvider(
    HttpContext? httpContext,
    IConfiguration systemConfiguration
    )
  {
    HttpContext = httpContext;
    SystemConfiguration = systemConfiguration;
  }
}
