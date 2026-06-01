namespace Business.Interfaces;

public interface IFeature<TRequest, TResponse>
{
  Task<TResponse> HandleAsync(TRequest request);
}

public interface IFeature<TResponse>
{
  Task<TResponse> HandleAsync();
}
