using System.Text;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.Api.Results;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Services;

public class ParsingService : IParsingService
{
    private readonly IEnumerable<IContentParser> _parsers;

    public ParsingService(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers;
    }

    public ParseResult Parse(PayloadRequestDto request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var parser = _parsers.FirstOrDefault(p => p.SupportedType == request.Type)
            ?? throw new UnsupportedContentTypeException(request.Type.ToString());

        string decodedContent;
        try
        {
            byte[] bytes = Convert.FromBase64String(request.Content);
            decodedContent = Encoding.UTF8.GetString(bytes);
        }
        catch (FormatException ex)
        {
            throw new InvalidBase64Exception("Invalid Base64 string format.", ex);
        }

        return parser.Parse(decodedContent);
    }
}
