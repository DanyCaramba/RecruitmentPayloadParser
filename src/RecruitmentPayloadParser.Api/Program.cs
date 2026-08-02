using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using RecruitmentPayloadParser.Api.Middleware;
using RecruitmentPayloadParser.Api.Parsers;
using RecruitmentPayloadParser.Api.Services;
using RecruitmentPayloadParser.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<PayloadRequestValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IParsingService, ParsingService>();
builder.Services.AddScoped<IContentParser, CsvContentParser>();
builder.Services.AddScoped<IContentParser, InternalJsonContentParser>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
