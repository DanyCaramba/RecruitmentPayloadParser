namespace RecruitmentPayloadParser.Api.Exceptions;

public class UnsupportedContentTypeException : AppException
{
    public UnsupportedContentTypeException(string type) 
        : base($"Unsupported content type: {type}") { }
}
