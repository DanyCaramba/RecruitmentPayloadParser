using System.Text.Json;

namespace RecruitmentPayloadParser.Api.Parsers;

public record ParseResult(
    int ProcessedCount,
    IReadOnlyCollection<JsonElement> Data
);
