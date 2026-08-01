using System.Text.Json;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public interface IContentParser
{
    ContentType SupportedType { get; }

    Task<IReadOnlyCollection<JsonElement>> ParseAsync(string content);
}
