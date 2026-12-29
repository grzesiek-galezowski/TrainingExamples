using System.Text.Json.Nodes;
using Core.NullableReferenceTypesExtensions;

namespace ServiceSpecificationBuildingBlocks.Operations;

public interface IHealthCheckTestCondition
{
  HealthCheckMatchResult IsSatisfied(string actual);

  static IHealthCheckTestCondition Text(string expected)
  {
    return new RawTextCondition(expected);
  }

  static IHealthCheckTestCondition Json(string expected)
  {
    return new JsonCondition(expected);
  }
}

public class RawTextCondition(string expected) : IHealthCheckTestCondition
{
  public HealthCheckMatchResult IsSatisfied(string actual)
  {
    return actual == expected
      ? new HealthCheckMatchResult.HealthCheckMatchSuccess()
      : new HealthCheckMatchResult.HealthCheckMatchFailure($"Expected health check response body to be '{expected}', but was '{actual}'.");
  }
}

public class JsonCondition(string json) : IHealthCheckTestCondition
{
  public HealthCheckMatchResult IsSatisfied(string actual)
  {
    var expectedJson = JsonNode.Parse(json).OrThrow().AsObject();
    JsonNode? actualJsonNode;
    try
    {
      actualJsonNode = JsonNode.Parse(actual);
    }
    catch (System.Text.Json.JsonException exception)
    {
      return new HealthCheckMatchResult.HealthCheckMatchFailure(
        $"Expected health check response body to be a JSON object, but parsing failed: {exception.Message}. Actual response: '{actual}'.");
    }

    if (actualJsonNode is not JsonObject actualJson)
    {
      return new HealthCheckMatchResult.HealthCheckMatchFailure(
        $"Expected health check response body to be a JSON object, but was {actualJsonNode?.ToJsonString() ?? "null"}.");
    }

    foreach (var property in expectedJson)
    {
      var expectedValue = property.Value?.ToJsonString() ?? "null";
      if (!actualJson.TryGetPropertyValue(property.Key, out var actualValue))
      {
        return new HealthCheckMatchResult.HealthCheckMatchFailure(
          $"Expected JSON health check response to contain property '{property.Key}' with value {expectedValue}, but the property was missing.");
      }

      if (!JsonNode.DeepEquals(actualValue, property.Value))
      {
        return new HealthCheckMatchResult.HealthCheckMatchFailure(
          $"Expected JSON health check response property '{property.Key}' to be {expectedValue}, but was {actualValue?.ToJsonString() ?? "null"}.");
      }
    }

    return new HealthCheckMatchResult.HealthCheckMatchSuccess();
  }
}