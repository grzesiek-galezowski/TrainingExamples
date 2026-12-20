namespace TrackClinic.EndpointHandlers;

public interface IServiceEndpoint
{
  Task Handle(CancellationToken cancellationToken);
}