using RecruitmentPayloadParser.Api.Results;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Services;

public interface IParsingService
{
    ParseResult Parse(PayloadRequestDto request);
}
