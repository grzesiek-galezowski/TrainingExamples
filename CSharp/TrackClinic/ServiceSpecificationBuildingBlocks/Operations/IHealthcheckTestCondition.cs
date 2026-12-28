using System.Text.Json.Nodes;
using Core.NullableReferenceTypesExtensions;

namespace ServiceSpecificationBuildingBlocks.Operations;

public interface IHealthcheckTestCondition
{
  bool IsSatisfied(string actual);

  static IHealthcheckTestCondition Text(string expected)
  {
    return new RawTextCondition(expected);
  }

  static IHealthcheckTestCondition Json(string expected)
  {
    return new JsonCondition(expected);
  }
}

public class RawTextCondition(string expected) : IHealthcheckTestCondition
{
  public bool IsSatisfied(string actual)
  {
    return actual == expected;
  }
}

public class JsonCondition(string json) : IHealthcheckTestCondition
{
  public bool IsSatisfied(string actual)
  {
    var actualJson = JsonNode.Parse(actual).OrThrow().AsObject();
    var expectedJson = JsonNode.Parse(json).OrThrow().AsObject();
    return expectedJson.All(property =>
      actualJson.AsObject().TryGetPropertyValue(property.Key, out var actualValue) &&
      JsonNode.DeepEquals(actualValue, property.Value));
  }
}
