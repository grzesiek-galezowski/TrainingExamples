using System.Text.Json;
using Aspire.Hosting.Dotnet;
using AtmaFileSystem;
using AtmaFileSystem.IO;
using MongoDB.Driver;

namespace TrackClinic.AppHost;

public partial class Program
{
  public static void Main(string[] args)
  {
    var builder = DistributedApplication.CreateBuilder(args);

    const string realm = "track-clinic";

    var keycloak = CreateKeycloak(builder);
    var authority = ReferenceExpression.Create($"{keycloak.GetEndpoint("http")}/realms/{realm}");
    var metadata = ReferenceExpression.Create($"{authority}/.well-known/openid-configuration");

    var zipkin = CreateZipkinOtel(builder);
    var trackClinic = CreateTrackClinic(builder, zipkin, keycloak, authority, metadata);
    var demoUi = CreateDemoUi(builder, trackClinic, zipkin, authority, metadata, realm, keycloak);
    var prometheus = CreatePrometheus(builder, trackClinic, demoUi);
    var grafana = CreateGrafana(builder, prometheus, zipkin);

    builder.Build().Run();
  }

  private static IResourceBuilder<DotnetProjectResource> CreateDemoUi(IDistributedApplicationBuilder distributedApplicationBuilder, IResourceBuilder<DotnetProjectResource> trackClinic, IResourceBuilder<ContainerResource> zipkin, ReferenceExpression authority, ReferenceExpression metadata, string realm, IResourceBuilder<ContainerResource> keycloak)
  {
    return distributedApplicationBuilder.AddDotnetProject(
        "DemoUi",
        ResolveAppHostPath("../DemoUi/DemoUi.csproj"))
      .WithReference(trackClinic)
      .WithReference(zipkin.GetEndpoint("http"))
      .WithHttpHealthCheck("/health/ready")
      .WithEnvironment("OpenTelemetry__Endpoint", zipkin.GetEndpoint("http"))
      .WithEnvironment("Keycloak__Authority", authority)
      .WithEnvironment("Keycloak__MetadataAddress", metadata)
      .WithEnvironment("Keycloak__RequireHttpsMetadata", "false")
      .WithEnvironment("Keycloak__Realm", realm)
      .WithEnvironment("Keycloak__ClientId", "track-clinic-api")
      .WithEnvironment("Keycloak__Username", "artist-user")
      .WithEnvironment("Keycloak__Password", "password")
      .WaitFor(trackClinic)
      .WaitFor(keycloak);
  }

  private static IResourceBuilder<ContainerResource> CreatePrometheus(
    IDistributedApplicationBuilder builder,
    IResourceBuilder<DotnetProjectResource> trackClinic,
    IResourceBuilder<DotnetProjectResource> demoUi)
  {
    var targetsDirectory = AtmaFileSystem.IO.TempDirectory.CreateTempSubdirectory(
      "trackclinic-prometheus-targets-");

    var trackClinicFile = FileName.Value("track-clinic.json");
    var demoUiFile = FileName.Value("demo-ui.json");

    var targetFiles = new Dictionary<string, FileName>
    {
      [trackClinic.Resource.Name] = trackClinicFile,
      [demoUi.Resource.Name] = demoUiFile
    };

    targetsDirectory.Add(trackClinicFile).WriteAllText("[]");
    targetsDirectory.Add(demoUiFile).WriteAllText("[]");

    builder.Eventing.Subscribe<ResourceEndpointsAllocatedEvent>(async (@event, _) =>
    {
      if (!targetFiles.TryGetValue(@event.Resource.Name, out var fileName) ||
          @event.Resource is not IResourceWithEndpoints resource)
      {
        return;
      }

      var endpoint = resource.GetEndpoint("http");
      var target = $"host.docker.internal:{new Uri(endpoint.Url).Port}";
      var targets = new[] { new { targets = new[] { target } } };
      await targetsDirectory.Add(fileName).WriteAllTextAsync(JsonSerializer.Serialize(targets), _);
    });

    return builder.AddContainer("prometheus", "prom/prometheus", "latest")
      .WithHttpEndpoint(targetPort: 9090, name: "http")
      .WithHttpHealthCheck("/-/healthy")
      .WithBindMount(ResolveAppHostPath(Path.Combine("..", "prometheus.yml")), "/etc/prometheus/prometheus.yml")
      .WithBindMount(targetsDirectory.ToString(), "/etc/prometheus/targets");
  }

  private static IResourceBuilder<ContainerResource> CreateZipkinOtel(IDistributedApplicationBuilder builder)
  {
    return builder.AddContainer("zipkin", "ghcr.io/openzipkin-contrib/zipkin-otel", "0.3.0")
      .WithHttpEndpoint(targetPort: 9411, name: "http")
      .WithEnvironment("MEM_MAX_SPANS", "100000");
  }

  private static IResourceBuilder<ContainerResource> CreateGrafana(IDistributedApplicationBuilder builder, IResourceBuilder<ContainerResource> prometheus, IResourceBuilder<ContainerResource> zipkin)
  {
    return builder.AddContainer("grafana", "grafana/grafana", "latest")
      .WithHttpEndpoint(targetPort: 3000, name: "http")
      .WithBindMount(ResolveAppHostPath(Path.Combine("..", "grafana", "provisioning")), "/etc/grafana/provisioning")
      .WithEnvironment("GF_SECURITY_ADMIN_USER", "admin")
      .WithEnvironment("GF_SECURITY_ADMIN_PASSWORD", "admin")
      .WithEnvironment("GF_AUTH_ANONYMOUS_ENABLED", "true")
      .WithEnvironment("GF_AUTH_ANONYMOUS_ORG_ROLE", "Admin")
      .WithEnvironment("PROMETHEUS_URL", prometheus.GetEndpoint("http"))
      .WithEnvironment("ZIPKIN_URL", zipkin.GetEndpoint("http"))
      .WithHttpHealthCheck("/api/health")
      .WaitFor(prometheus)
      .WaitFor(zipkin);
  }

  private static IResourceBuilder<ContainerResource> CreateKeycloak(IDistributedApplicationBuilder builder)
  {
    var resourceBuilder = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.0")
      .WithHttpEndpoint(targetPort: 8080, name: "http")
      .WithEnvironment("KEYCLOAK_ADMIN", "admin")
      .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
      .WithBindMount(
        ResolveAppHostPath(Path.Combine("..", "keycloak", "track-clinic-realm.json")),
        "/opt/keycloak/data/import/track-clinic-realm.json")
      .WithArgs("start-dev", "--import-realm");
    return resourceBuilder;
  }

  private static IResourceBuilder<DotnetProjectResource> CreateTrackClinic(
    IDistributedApplicationBuilder builder,
    IResourceBuilder<ContainerResource> zipkin,
    IResourceBuilder<ContainerResource> keycloak,
    ReferenceExpression authority,
    ReferenceExpression metadata)
  {
    const string databaseName = "TrackClinic";
    var mongoPassword = builder.AddParameter("mongodb-password", value: "admin"); // not production use
    var mongodb = builder.AddMongoDB("mongodb", password: mongoPassword)
      .WithDataVolume() // to mount a volume to persist data across container restarts
      .AddDatabase(databaseName);
    
    DropDatabaseOnMongoContainerReady(builder, mongodb, databaseName);
    
    var trackClinic = builder.AddDotnetProject(
        "TrackClinicService",
        ResolveAppHostPath("../TrackClinic/TrackClinic.csproj"))
      .WithReference(mongodb)
      .WithReference(zipkin.GetEndpoint("http"))
      .WithHttpHealthCheck("/health/ready")
      .WithEnvironment("DatabaseInfo__ConnectionString", mongodb.Resource.ConnectionStringExpression)
      .WithEnvironment("Keycloak__Enabled", "true")
      .WithEnvironment("Keycloak__Authority", authority)
      .WithEnvironment("Keycloak__MetadataAddress", metadata)
      .WithEnvironment("Keycloak__RequireHttpsMetadata", "false")
      .WithEnvironment("OpenTelemetry__Endpoint", zipkin.GetEndpoint("http"))
      .WaitFor(keycloak)
      .WaitFor(mongodb)
      .WaitFor(zipkin);
    return trackClinic;
  }

  private static void DropDatabaseOnMongoContainerReady(IDistributedApplicationBuilder builder, IResourceBuilder<MongoDBDatabaseResource> mongodb,
    string databaseName)
  {
    builder.Eventing.Subscribe<ResourceReadyEvent>(mongodb.Resource, async (_, cancellationToken) =>
    {
      var connectionString = await mongodb.Resource.ConnectionStringExpression.GetValueAsync(cancellationToken);
      using var mongoClient = new MongoClient(connectionString);
      await mongoClient.DropDatabaseAsync(databaseName, cancellationToken);
    });
  }

  private static string ResolveAppHostPath(string relativePath)
  {
    var originalSolutionPath = Environment.GetEnvironmentVariable("NCrunch.OriginalSolutionPath");
    if (string.IsNullOrWhiteSpace(originalSolutionPath))
    {
      return relativePath;
    }

    var solutionDirectory = Path.GetDirectoryName(originalSolutionPath);
    return string.IsNullOrEmpty(solutionDirectory)
      ? relativePath
      : Path.GetFullPath(Path.Combine(solutionDirectory, "TrackClinic.AppHost", relativePath));
  }
}