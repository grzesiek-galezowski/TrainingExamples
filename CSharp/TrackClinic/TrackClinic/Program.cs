using Core.NullableReferenceTypesExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using Serilog;
using ServiceBuildingBlocks;
using TrackClinic.Adapters.Configuration;
using TrackClinic.ContainerConfiguration;
using TrackClinic.EndpointHandlers;
using ILogger = Serilog.ILogger;

namespace TrackClinic;

public class Program
{
  public static async Task Main(string[] args)
  {
    Log.Logger = LoggingConfigurations.ConfigureBootstrapLogger(new LoggerConfiguration());

    try
    {
      Log.Information("Starting web host");
      var builder = WebApplication.CreateBuilder(args);
      var appConfig = AppConfig.From(builder.Configuration);

      builder.Host.UseSerilog((_, _, configuration) => LoggingConfigurations.ConfigureServiceLogging(
        configuration,
        appConfig.Logging.DefaultLevel,
        appConfig.Logging.MicrosoftOverride));
      //bug logging tests
      //bug config reading tests
      var connectionString = appConfig.DatabaseInfo.ConnectionString.OrThrow();

      builder.Services.AddSingleton<ServiceLogicRoot>(ctx => new ServiceLogicRoot(
        connectionString,
        ctx.GetRequiredService<ILogger>()));
      builder.Services.AddProblemDetails();
      builder.Services.AddValidation();

      builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options => { AuthorizationConfiguration.ConfigureBearerTokenHandling(options, appConfig); });
      builder.Services.AddAuthorization(AuthorizationConfiguration.ConfigureRoles);

      // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
      builder.Services.AddOpenApi(OpenApiConfiguration.ConfigureOpenApiDocument);
      HealthChecksConfiguration.AddTo(builder);
      OpenTelemetryConfiguration.AddTo(builder, appConfig.OpenTelemetry, [], [TrackClinicMetrics.MeterName]);

      var app = builder.Build();
      var serviceLogicRoot = app.Services.GetRequiredService<ServiceLogicRoot>();
      app.UseSerilogRequestLogging();
      app.UseExceptionHandler();

      // Configure the HTTP request pipeline.
      if (app.Environment.IsDevelopment())
      {
        app.MapOpenApi();
        app.MapScalarApiReference();
      }

      HealthChecksConfiguration.Map(app);
      OpenTelemetryConfiguration.Map(app);
      app.UseAuthentication();
      app.UseAuthorization();

      app.MapPost(
          "api/v1/artists/{artistName}/songs",
          async (HttpContext httpContext, string artistName, [FromBody] CreateSongRequestDto? request) =>
          {
            await serviceLogicRoot.CreateCreateSongProjectEndpoint(artistName, request, httpContext)
              .Handle(httpContext.RequestAborted);
          })
        .WithName("CreateSongProject")
        .WithTags("Songs")
        .WithSummary("Creates a new song project")
        .WithDescription("Initializes a new song project for the specified artist with the given title.")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationConfiguration.DefaultPolicyName);
      
      app.MapGet(
          "api/v1/artists/{artistName}/songs/{songName}",
          async (HttpContext httpContext, string artistName, string songName) =>
          {
            //bug continue the refactoring to move the logic into a separate endpoint class
            await serviceLogicRoot.CreateGetSongDetailsEndpoint(httpContext, artistName, songName).Handle(httpContext.RequestAborted);
          })
        .WithName("GetSongDetails")
        .WithTags("Songs")
        .WithSummary("Gets details of a song project")
        .WithDescription("Retrieves the full details of a specific song project, including milestones and timeline.")
        .Produces<SongDetailsDto>()
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationConfiguration.DefaultPolicyName);

      await serviceLogicRoot.EnsureDbConfigured(CancellationToken.None);

      await app.RunAsync();
    }
    catch (Exception ex)
    {
      Log.Fatal(ex, "Host terminated unexpectedly");
    }
    finally
    {
      await Log.CloseAndFlushAsync();
    }
  }
}