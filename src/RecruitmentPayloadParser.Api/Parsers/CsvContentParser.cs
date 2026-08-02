using System.Globalization;
using System.IO;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public class CsvContentParser : IContentParser
{
    private readonly ILogger<CsvContentParser> _logger;

    public CsvContentParser(ILogger<CsvContentParser> logger)
    {
        _logger = logger;
    }

    public ContentType SupportedType => ContentType.CSV;

    public ParseResult Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ParsingException("CSV content is empty.");
        }

        var trimmed = content.TrimStart();
        if (trimmed.StartsWith("[") || trimmed.StartsWith("{"))
        {
            throw new ParsingException("Invalid CSV format: Content appears to be JSON data.");
        }

        try
        {
            _logger.LogDebug("Parsing CSV content");
            using var reader = new StringReader(content);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<dynamic>();
            var results = new List<JsonElement>();

            foreach (var record in records)
            {
                var jsonElement = JsonSerializer.SerializeToElement(record);
                results.Add(jsonElement);
            }

            _logger.LogDebug("CSV content parsed successfully");
            return new ParseResult(results.Count, results.AsReadOnly());
        }
        catch (CsvHelperException ex)
        {
            throw new ParsingException("Failed to parse CSV content using CsvHelper.", ex);
        }
    }
}
