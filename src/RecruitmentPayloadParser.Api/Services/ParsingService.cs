using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Services;

public class ParsingService : IParsingService
{
    private readonly IEnumerable<IContentParser> _parsers;
    private readonly ILogger<ParsingService> _logger;

    public ParsingService(IEnumerable<IContentParser> parsers, ILogger<ParsingService> logger)
    {
        _parsers = parsers;
        _logger = logger;
    }
    public ParseResult Parse(PayloadRequestDto request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        _logger.LogDebug("Selecting parser for content type {ContentType}", request.Type);

        var parser = _parsers.FirstOrDefault(p => p.SupportedType == request.Type);
        if (parser == null)
        {
            throw new UnsupportedContentTypeException(request.Type.ToString());
        }

        string decodedContent;
        try
        {
            byte[] bytes = Convert.FromBase64String(request.Content);
            decodedContent = Encoding.UTF8.GetString(bytes);
            _logger.LogDebug("Decoded Base64 payload content");
        }
        catch (FormatException ex)
        {
            throw new InvalidBase64Exception("Invalid Base64 string format.", ex);
        }

        var result = parser.Parse(decodedContent);
        _logger.LogInformation("Parser {ParserType} completed successfully.", parser.GetType().Name);

        return result;
    }
}
