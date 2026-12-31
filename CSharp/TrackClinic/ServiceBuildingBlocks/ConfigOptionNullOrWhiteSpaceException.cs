using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace ServiceBuildingBlocks;

public sealed class ConfigOptionNullOrWhiteSpaceException(string? optionName, string? configOption)
  : ArgumentException(
    $"Configuration option '{optionName}' cannot be {(configOption is null ? "null" : "empty or whitespace")}.",
    optionName)
{
  public new static void ThrowIfNullOrWhiteSpace(
    [NotNull] string? configOption,
    [CallerArgumentExpression(nameof(configOption))] string? optionName = null)
  {
    if (string.IsNullOrWhiteSpace(configOption))
    {
      throw new ConfigOptionNullOrWhiteSpaceException(optionName, configOption);
    }
  }
}