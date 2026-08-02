using System.Text.Json;
using FluentAssertions;
using Moq;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.Enums;
using RecruitmentPayloadParser.Tests.Helpers;

namespace RecruitmentPayloadParser.Tests.Unit.Services;

public class ParsingServiceTests
{
    private static Mock<IContentParser> CreateMockParser(
        ContentType supportedType,
        ParseResult? result = null)
    {
        var mock = new Mock<IContentParser>();
        mock.Setup(p => p.SupportedType).Returns(supportedType);

        if (result is not null)
            mock.Setup(p => p.Parse(It.IsAny<string>())).Returns(result);

        return mock;
    }

    [Fact]
    public void Parse_ShouldDecodeBase64AndReturnResult_WhenInputIsValid()
    {
        var plainContent = """{"name":"test"}""";
        var base64Content = TestHelpers.ToBase64(plainContent);
        var expectedData = new List<JsonElement>
        {
            JsonSerializer.SerializeToElement(new { name = "test" })
        };
        var expectedResult = new ParseResult(1, expectedData.AsReadOnly());
        var mockParser = CreateMockParser(ContentType.INTERNAL_JSON, expectedResult);
        var service = TestHelpers.CreateService(mockParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.INTERNAL_JSON, base64Content);

        var result = service.Parse(request);

        result.Should().NotBeNull();
        result.ProcessedCount.Should().Be(1);
        result.Data.Should().HaveCount(1);
        mockParser.Verify(p => p.Parse(plainContent), Times.Once);
    }

    [Fact]
    public void Parse_ShouldInvokeCsvParser_WhenContentTypeIsCsv()
    {
        var csvContent = "Name,Age\nJohn,30";
        var base64Content = TestHelpers.ToBase64(csvContent);
        var expectedResult = new ParseResult(1, new List<JsonElement>().AsReadOnly());
        var csvParser = CreateMockParser(ContentType.CSV, expectedResult);
        var jsonParser = CreateMockParser(ContentType.INTERNAL_JSON);
        var service = TestHelpers.CreateService(csvParser.Object, jsonParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.CSV, base64Content);

        service.Parse(request);

        csvParser.Verify(p => p.Parse(csvContent), Times.Once);
        jsonParser.Verify(p => p.Parse(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Parse_ShouldInvokeJsonParser_WhenContentTypeIsInternalJson()
    {
        var jsonContent = """{"key":"value"}""";
        var base64Content = TestHelpers.ToBase64(jsonContent);
        var expectedResult = new ParseResult(1, new List<JsonElement>().AsReadOnly());
        var csvParser = CreateMockParser(ContentType.CSV);
        var jsonParser = CreateMockParser(ContentType.INTERNAL_JSON, expectedResult);
        var service = TestHelpers.CreateService(csvParser.Object, jsonParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.INTERNAL_JSON, base64Content);

        service.Parse(request);

        jsonParser.Verify(p => p.Parse(jsonContent), Times.Once);
        csvParser.Verify(p => p.Parse(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Parse_ShouldThrowInvalidBase64Exception_WhenContentIsNotValidBase64()
    {
        var mockParser = CreateMockParser(ContentType.CSV);
        var service = TestHelpers.CreateService(mockParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.CSV, "!!!not-valid-base64!!!");

        var act = () => service.Parse(request);

        act.Should().Throw<InvalidBase64Exception>()
            .WithMessage("*Base64*");
    }

    [Fact]
    public void Parse_ShouldThrowUnsupportedContentTypeException_WhenNoParserExists()
    {
        var csvParser = CreateMockParser(ContentType.CSV);
        var service = TestHelpers.CreateService(csvParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.INTERNAL_JSON, TestHelpers.ToBase64("data"));

        var act = () => service.Parse(request);

        act.Should().Throw<UnsupportedContentTypeException>()
            .WithMessage("*INTERNAL_JSON*");
    }

    [Fact]
    public void Parse_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        var service = TestHelpers.CreateService();

        var act = () => service.Parse(null!);

        act.Should().Throw<ArgumentNullException>()
            .And.ParamName.Should().Be("request");
    }

    [Fact]
    public void Parse_ShouldPropagateParsingException_WhenParserThrows()
    {
        var mockParser = new Mock<IContentParser>();
        mockParser.Setup(p => p.SupportedType).Returns(ContentType.CSV);
        mockParser.Setup(p => p.Parse(It.IsAny<string>())).Throws(new ParsingException("Invalid data format."));
        var service = TestHelpers.CreateService(mockParser.Object);
        var request = TestHelpers.CreateRequest(ContentType.CSV, TestHelpers.ToBase64("bad-data"));

        var act = () => service.Parse(request);

        act.Should().Throw<ParsingException>()
            .WithMessage("Invalid data format.");
    }
}
