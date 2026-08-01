using Microsoft.AspNetCore.Mvc;
using RecruitmentPayloadParser.Api.Services;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class ParseController : ControllerBase
{
    private readonly IParsingService _parsingService;

    public ParseController(IParsingService parsingService)
    {
        _parsingService = parsingService;
    }

    [HttpPost("parse-content")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(PayloadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public IActionResult ParseContent([FromBody] PayloadRequestDto request)
    {
        var result = _parsingService.Parse(request);

        var response = new PayloadResponseDto
        {
            Success = true,
            Message = "Content parsed successfully.",
            ProcessedCount = result.ProcessedCount,
            ParsedData = result.Data
        };

        return Ok(response);
    }
}
