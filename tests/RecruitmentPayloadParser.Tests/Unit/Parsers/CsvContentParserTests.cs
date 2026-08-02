using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Parsers;

namespace RecruitmentPayloadParser.Tests.Unit.Parsers;

public class CsvContentParserTests
{
    private readonly CsvContentParser _parser = new(NullLogger<CsvContentParser>.Instance);


    [Fact]
    public void Parse_ShouldReturnCorrectResult_WhenCsvIsValid()
    {
        var csv = "Name,Age,City\nAlice,30,Warsaw\nBob,25,Krakow";

        var result = _parser.Parse(csv);

        result.ProcessedCount.Should().Be(2);
        result.Data.Should().HaveCount(2);

        var firstRecord = result.Data.First();
        firstRecord.GetProperty("Name").GetString().Should().Be("Alice");
        firstRecord.GetProperty("Age").GetString().Should().Be("30");
        firstRecord.GetProperty("City").GetString().Should().Be("Warsaw");

        var secondRecord = result.Data.Last();
        secondRecord.GetProperty("Name").GetString().Should().Be("Bob");
        secondRecord.GetProperty("Age").GetString().Should().Be("25");
        secondRecord.GetProperty("City").GetString().Should().Be("Krakow");
    }

    [Fact]
    public void Parse_ShouldReturnSingleRecord_WhenCsvHasOneRow()
    {
        var csv = "Id,Value\n1,Test";

        var result = _parser.Parse(csv);

        result.ProcessedCount.Should().Be(1);
        result.Data.Should().ContainSingle();

        var record = result.Data.First();
        record.GetProperty("Id").GetString().Should().Be("1");
        record.GetProperty("Value").GetString().Should().Be("Test");
    }

    [Fact]
    public void Parse_ShouldReturnEmptyResult_WhenContentIsHeaderOnly()
    {
        var csv = "Name,Age";

        var result = _parser.Parse(csv);

        result.ProcessedCount.Should().Be(0);
        result.Data.Should().BeEmpty();
    }

    [Fact]
    public void Parse_ShouldThrowParsingException_WhenContentIsEmptyString()
    {
        var act = () => _parser.Parse(string.Empty);

        act.Should().Throw<RecruitmentPayloadParser.Api.Exceptions.ParsingException>()
            .WithMessage("CSV content is empty.");
    }

    [Fact]
    public void Parse_ShouldThrowParsingException_WhenContentIsJson()
    {
        var jsonContent = """[{"id": 1, "name": "John"}]""";

        var act = () => _parser.Parse(jsonContent);

        act.Should().Throw<RecruitmentPayloadParser.Api.Exceptions.ParsingException>()
            .WithMessage("*appears to be JSON data*");
    }
}
