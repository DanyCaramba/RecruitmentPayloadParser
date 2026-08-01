using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.DTOs
{
    public class PayloadRequestDto
    {
        public ContentType Type { get; set; }
        public string Content { get; set; } = string.Empty;

    }
}
