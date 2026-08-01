using System.Text.Json;

namespace RecruitmentPayloadParser.Api.Results;

public record ParseResult(
    int ProcessedCount,
    IReadOnlyCollection<JsonElement> Data
);
