namespace RecruitmentPayloadParser.Api.Results
{
    public class ParseResult
    {
        public int ProcessedCount { get; set; }
        public object Data { get; set; } = default!;
    }
}
