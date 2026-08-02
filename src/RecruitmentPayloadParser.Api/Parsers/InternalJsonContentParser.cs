using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public class InternalJsonContentParser : IContentParser
{
    private readonly ILogger<InternalJsonContentParser> _logger;

    public InternalJsonContentParser(ILogger<InternalJsonContentParser> logger)
    {
        _logger = logger;
    }

    public ContentType SupportedType => ContentType.INTERNAL_JSON;

    public ParseResult Parse(string content)
    {
        try
        {
            _logger.LogDebug("Parsing Internal JSON content");
            using var doc = JsonDocument.Parse(content!);
            var root = doc.RootElement;

            var results = new List<JsonElement>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in root.EnumerateArray())
                {
                    if (element.ValueKind != JsonValueKind.Object)
                    {
                        throw new ParsingException(
                            "Internal JSON array must contain only objects.");
                    }

                    results.Add(element.Clone());
                }
            }
            else if (root.ValueKind == JsonValueKind.Object)
            {
                results.Add(root.Clone());
            }
            else
            {
                throw new ParsingException(
                    "Internal JSON content must be an object or array of objects.");
            }

            _logger.LogDebug("Internal JSON parsed successfully");
            return new ParseResult(results.Count, results.AsReadOnly());
        }
        catch (JsonException ex)
        {
            throw new ParsingException("Invalid JSON format.", ex);
        }
    }
}
