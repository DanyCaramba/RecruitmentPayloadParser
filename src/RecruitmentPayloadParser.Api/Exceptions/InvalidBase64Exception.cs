namespace RecruitmentPayloadParser.Api.Exceptions;

public class InvalidBase64Exception : AppException
{
    public InvalidBase64Exception(string message) 
        : base(message) { }

    public InvalidBase64Exception(string message, Exception innerException)
        : base(message, innerException) { }
}
