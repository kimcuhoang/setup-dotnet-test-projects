using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Routing.Patterns;

namespace DNP.ThisIsAMainService.Common.SliceEndpoints;

public interface ISliceEndpoint
{
    string Route { get; }
    string FullPrefix { get; }
    RouteHandlerBuilder Map(ISliceEndpointGroup group);

    public string GetUrl(params object[] args)
    {
        var template = this.FullPrefix;
        var pattern = RoutePatternFactory.Parse(template);
        var parameterCount = pattern.Parameters.Count;
        if (args.Length != parameterCount)
        {
            throw new ArgumentException(
                $"The route '{template}' has {parameterCount} parameter(s), but {args.Length} value(s) were given.",
                nameof(args));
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
                        var content = Uri.EscapeDataString(string.Format(CultureInfo.InvariantCulture, "{0}", args[next++]));
                        text.Append(content);
                        break;
                    case RoutePatternLiteralPart literal:
                        text.Append(literal.Content);
                        break;
                }
            }

            segments.Add(text.ToString());
        }

        return $"/{string.Join('/', segments)}";
    }
}