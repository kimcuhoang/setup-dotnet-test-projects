using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Routing.Patterns;

namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

/// <summary>Builds the URL of a route by filling in its parameters.</summary>
public static class SliceUrl
{
    /// <summary>
    /// Replaces the parameters of <paramref name="template"/>, left to right, with <paramref name="values"/>.
    /// Each value is formatted with the invariant culture and escaped, so it stays one path segment.
    /// </summary>
    /// <exception cref="ArgumentException">The number of values differs from the number of parameters.</exception>
    public static string For(string template, params object[] values)
    {
        var pattern = RoutePatternFactory.Parse(template);
        var parameterCount = pattern.Parameters.Count;
        if (values.Length != parameterCount)
        {
            throw new ArgumentException(
                $"The route '{template}' has {parameterCount} parameter(s), but {values.Length} value(s) were given.",
                nameof(values));
        }

        var next = 0;
        var segments = new List<string>();
        foreach (var segment in pattern.PathSegments)
        {
            var text = new StringBuilder();
            foreach (var part in segment.Parts)
            {
                switch (part)
                {
                    case RoutePatternParameterPart:
                        text.Append(Escape(values[next++]));
                        break;
                    case RoutePatternLiteralPart literal:
                        text.Append(literal.Content);
                        break;
                }
            }

            segments.Add(text.ToString());
        }

        return "/" + string.Join('/', segments);
    }

    private static string Escape(object value) =>
        Uri.EscapeDataString(string.Format(CultureInfo.InvariantCulture, "{0}", value));
}