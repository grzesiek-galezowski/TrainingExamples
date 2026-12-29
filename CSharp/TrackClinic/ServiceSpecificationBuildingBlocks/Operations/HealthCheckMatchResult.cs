namespace ServiceSpecificationBuildingBlocks.Operations;

public union HealthCheckMatchResult(HealthCheckMatchResult.HealthCheckMatchSuccess, HealthCheckMatchResult.HealthCheckMatchFailure)
{
  public static HealthCheckMatchSuccess Success = new();

  public record HealthCheckMatchFailure(string Message);
  public readonly record struct HealthCheckMatchSuccess;

}
