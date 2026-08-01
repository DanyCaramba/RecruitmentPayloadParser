using System.Globalization;
using System.IO;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using RecruitmentPayloadParser.Api.Exceptions;
using RecruitmentPayloadParser.Api.Results;
using RecruitmentPayloadParser.Enums;

namespace RecruitmentPayloadParser.Api.Parsers;

public class CsvContentParser : IContentParser
{
    public ContentType SupportedType => ContentType.CSV;

    public ParseResult Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new ParseResult(0, Array.Empty<JsonElement>());
        }

        try
        {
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

            return new ParseResult(results.Count, results.AsReadOnly());
        }
        catch (Exception ex) when (ex is not ParsingException)
        {
            throw new ParsingException("Failed to parse CSV content using CsvHelper.", ex);
        }
    }
}
