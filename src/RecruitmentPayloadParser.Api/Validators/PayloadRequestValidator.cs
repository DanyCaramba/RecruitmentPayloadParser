using FluentValidation;
using RecruitmentPayloadParser.DTOs;

namespace RecruitmentPayloadParser.Api.Validators;

public class PayloadRequestValidator : AbstractValidator<PayloadRequestDto>
{
    public PayloadRequestValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Content type is invalid or unsupported.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content cannot be empty");

        RuleFor(x => x.Content.Length)
            .LessThanOrEqualTo(10_000_000)
            .WithMessage("Payload too large. Maximum size: 10 MB");
    }
}
