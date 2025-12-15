namespace mobil.Transformers;
using Microsoft.AspNetCore.Routing;
using System.Text.RegularExpressions;

public class LowercaseTransformer : IOutboundParameterTransformer
{
    public string TransformOutbound(object value)
        => value?.ToString()?.ToLowerInvariant() ?? string.Empty;
}
