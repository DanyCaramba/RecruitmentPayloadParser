namespace RecruitmentPayloadParser.DTOs
{
    public class PayloadResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ProcessedCount { get; set; }
        public object? ParsedData { get; set; }
    }
}