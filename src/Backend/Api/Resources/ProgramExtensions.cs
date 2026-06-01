namespace Api.Resources;

public static class ProgramExtensions
{
  public static WebApplicationBuilder ConfigureEnvironment(this WebApplicationBuilder builder)
  {
    string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
    string jsonFile = $"appsettings.{environment}.json";

    builder
      .Configuration
      .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
      .AddJsonFile(jsonFile, optional: true);

    return builder;
  }
}
