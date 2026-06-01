using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Business.Interfaces;

public interface ISystemProvider
{
  HttpContext? HttpContext { get; }

  IConfiguration SystemConfiguration { get; }
}
