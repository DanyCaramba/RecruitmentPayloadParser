using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Parsers;

namespace RecruitmentPayloadParser.Tests.Unit.Parsers;

public class InternalJsonContentParserTests
{
    private readonly InternalJsonContentParser _parser = new(NullLogger<InternalJsonContentParser>.Instance);


    [Fact]
    public void Parse_ShouldReturnSingleItem_WhenJsonIsObject()
    {
        var json = """{"name":"Alice","age":30}""";

        var result = _parser.Parse(json);

        result.ProcessedCount.Should().Be(1);
        result.Data.Should().ContainSingle();

        var item = result.Data.First();
        item.GetProperty("name").GetString().Should().Be("Alice");
        item.GetProperty("age").GetInt32().Should().Be(30);
    }

    [Fact]
    public void Parse_ShouldReturnMultipleItems_WhenJsonIsArray()
    {
        var json = """[{"id":1},{"id":2},{"id":3}]""";

        var result = _parser.Parse(json);

        result.ProcessedCount.Should().Be(3);
        result.Data.Should().HaveCount(3);
        result.Data.ElementAt(0).GetProperty("id").GetInt32().Should().Be(1);
        result.Data.ElementAt(1).GetProperty("id").GetInt32().Should().Be(2);
        result.Data.ElementAt(2).GetProperty("id").GetInt32().Should().Be(3);
    }

    [Fact]
    public void Parse_ShouldThrowParsingException_WhenJsonIsInvalid()
    {
        var act = () => _parser.Parse("{not valid json}");

        act.Should().Throw<ParsingException>()
            .WithMessage("*Invalid JSON*");
    }

    [Fact]
    public void Parse_ShouldThrowException_WhenJsonIsNull()
    {
        var act = () => _parser.Parse(null!);

        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Parse_ShouldThrowParsingException_WhenArrayContainsNonObject()
    {
        var act = () => _parser.Parse("[1, 2, 3]");

        act.Should().Throw<ParsingException>()
            .WithMessage("*must contain only objects*");
    }

    [Fact]
    public void Parse_ShouldThrowParsingException_WhenJsonIsPrimitiveValue()
    {
        var act = () => _parser.Parse("\"just a string\"");

        act.Should().Throw<ParsingException>()
            .WithMessage("*must be an object or array*");
    }
}
