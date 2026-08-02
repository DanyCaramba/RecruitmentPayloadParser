namespace RecruitmentPayloadParser.Api.Exceptions;

public class ParsingException : AppException
{
    public ParsingException(string message) 
        : base(message) { }

    public ParsingException(string message, Exception inner) 
        : base(message, inner) { }
}
