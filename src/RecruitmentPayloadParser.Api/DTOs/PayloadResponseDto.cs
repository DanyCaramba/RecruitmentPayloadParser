namespace RecruitmentPayloadParser.DTOs
{
    public class PayloadResponseDto
    {
        public bool Success { get; set; }
        public int ProcessedCount { get; set; }
        public object? ParsedData { get; set; }
    }
}