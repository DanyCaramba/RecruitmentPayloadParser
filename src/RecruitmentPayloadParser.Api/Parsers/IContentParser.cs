using RecruitmentPayloadParser.Api.Results;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public interface IContentParser
{
    ContentType SupportedType { get; }

    ParseResult Parse(string content);
}
