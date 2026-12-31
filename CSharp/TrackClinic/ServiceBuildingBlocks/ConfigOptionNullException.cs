using System.Runtime.CompilerServices;

namespace ServiceBuildingBlocks;

public sealed class ConfigOptionNullException(string? optionName)
  : Exception($"Configuration option '{optionName}' cannot be null.")
{
  public static void ThrowIfNull(
    object? configOption,
    [CallerArgumentExpression(nameof(configOption))] string? optionName = null)
  {
    if (configOption is null)
    {
      throw new ConfigOptionNullException(optionName);
    }
  }
}