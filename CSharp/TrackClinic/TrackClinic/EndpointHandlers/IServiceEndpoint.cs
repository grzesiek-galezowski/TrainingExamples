namespace TrackClinic.EndpointHandlers;

public interface IServiceEndpoint
{
  Task Handle(HttpContext httpContext, CancellationToken cancellationToken);
}