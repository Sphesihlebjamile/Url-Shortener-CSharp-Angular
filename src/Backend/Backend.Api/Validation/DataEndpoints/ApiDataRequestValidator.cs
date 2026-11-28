namespace Backend.Api.Validation.DataEndpoints;

public class ApiDataRequestValidator : AbstractValidator<ApiDataRequest>
{
    private const string AllowedShortUrlCodeAndAliasCharacters = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_";

    public ApiDataRequestValidator(IHostEnvironment environment)
    {
        RuleFor(adr => adr.LongUrl)
            .NotNull()
            .NotEmpty()
                .WithMessage("A long URL is required")
            .MaximumLength(1000)
                .WithMessage("The long URL must not exceed 1000 characters")
            .MinimumLength(10)
                .WithMessage("The long URL must be at least 10 characters long")
            .Must((longUrl) => HttpUrlValidator.BeValidHttpUrl(longUrl, environment))
                .WithMessage("The long URL must be a valid HTTP or HTTPS URL with a valid domain")
            .When(adr => !string.IsNullOrWhiteSpace(adr.LongUrl) &&
                adr.LongUrl.Length is >= 10 and <= 1000,
                ApplyConditionTo.CurrentValidator);

        When(adr => adr.ExpiryDate != null, () => {
            RuleFor(adr => adr.ExpiryDate)
                .GreaterThan(DateTimeOffset.UtcNow)
                .LessThan(DateTimeOffset.MaxValue);
        });

        When(adr => adr.Alias != null, () =>
        {
            RuleFor(adr => adr.Alias)
                .NotEmpty()
                    .WithMessage("Invalid Alias value")
                .MinimumLength(8)
                    .WithMessage("An Alias is required to be between 8 and 100 characters")
                .MaximumLength(100)
                    .WithMessage("An Alias is required to be between 8 and 100 characters")
                .Must(MustOnlyContainAllowedCharacters)
                    .WithMessage("Invalid characters for URL Alias"); ;
        });
    }

    public static bool MustOnlyContainAllowedCharacters(string shortUrlCode)
    {
        return !shortUrlCode.Any(character => !AllowedShortUrlCodeAndAliasCharacters.Contains(character));
    }
}
