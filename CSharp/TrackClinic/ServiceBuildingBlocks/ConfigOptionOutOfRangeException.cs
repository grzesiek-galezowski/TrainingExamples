namespace ServiceBuildingBlocks;

public sealed class ConfigOptionOutOfRangeException(string? optionName, object? actualValue)
  : ArgumentOutOfRangeException(
    optionName,
    actualValue,
    $"{optionName} must be greater than 0")
{
  public static void ThrowIfNotGreaterThanZero(int? value, string? optionName)
  {
    if (value is <= 0)
    {
      throw new ConfigOptionOutOfRangeException(optionName, value);
    }
  }
}