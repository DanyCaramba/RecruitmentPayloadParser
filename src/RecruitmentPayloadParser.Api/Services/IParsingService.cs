using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Services;

public interface IParsingService
{
    ParseResult Parse(PayloadRequestDto request);
}
