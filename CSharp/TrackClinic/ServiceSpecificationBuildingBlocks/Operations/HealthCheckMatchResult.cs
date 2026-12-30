namespace ServiceSpecificationBuildingBlocks.Operations;

public readonly union HealthCheckMatchResult(HealthCheckMatchResult.HealthCheckMatchSuccess, HealthCheckMatchResult.HealthCheckMatchFailure)
{
  public static readonly HealthCheckMatchSuccess Success = new();

  public record HealthCheckMatchFailure(string Message);
  public readonly record struct HealthCheckMatchSuccess;
}
