using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.Api.Services;
using RecruitmentPayloadParser.DTOs;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Tests.Helpers;

public static class TestHelpers
{
    public static ParsingService CreateService(params IContentParser[] parsers)
        => new(parsers, NullLogger<ParsingService>.Instance);

    public static string ToBase64(string content)
        => Convert.ToBase64String(Encoding.UTF8.GetBytes(content));

    public static PayloadRequestDto CreateRequest(ContentType type, string content)
        => new() { Type = type, Content = content };
}

