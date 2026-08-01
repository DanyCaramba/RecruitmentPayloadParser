using System.Text.Json;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Results;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public class InternalJsonContentParser : IContentParser
{
    public ContentType SupportedType => ContentType.INTERNAL_JSON;

    public ParseResult Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new ParseResult(0, Array.Empty<JsonElement>());
        }

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;
            var results = new List<JsonElement>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in root.EnumerateArray())
                {
                    results.Add(element.Clone());
                }
            }
            else if (root.ValueKind == JsonValueKind.Object)
            {
                results.Add(root.Clone());
            }
            else
            {
                throw new ParsingException("Internal JSON content must be a JSON object or an array of objects.");
            }

            return new ParseResult(results.Count, results.AsReadOnly());
        }
        catch (JsonException ex)
        {
            throw new ParsingException($"Failed to deserialize internal JSON content: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is not ParsingException)
        {
            throw new ParsingException("Failed to parse internal JSON content.", ex);
        }
    }
}
