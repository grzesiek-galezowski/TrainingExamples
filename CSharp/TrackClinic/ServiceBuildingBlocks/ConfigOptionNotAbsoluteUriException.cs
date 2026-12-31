namespace ServiceBuildingBlocks;

public sealed class ConfigOptionNotAbsoluteUriException(string? parameterName)
  : ArgumentException($"{parameterName} must be an absolute URI", parameterName)
{
  public static void ThrowIfNotAbsolute(Uri uri, string? parameterName)
  {
    if (!uri.IsAbsoluteUri)
    {
      throw new ConfigOptionNotAbsoluteUriException(parameterName);
    }
  }
}