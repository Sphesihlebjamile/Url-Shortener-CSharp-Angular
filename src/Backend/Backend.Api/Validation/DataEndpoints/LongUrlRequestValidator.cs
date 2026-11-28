namespace Backend.Api.Validation.DataEndpoints;

public class LongUrlRequestValidator
{
    public static ValidationResult ValidateShortUrlCodeOrAlias(string shortUrlCode)
    {
        var validator = new InlineValidator<string>();

        validator.RuleFor(longUrl => longUrl)
            .NotEmpty()
                .WithMessage("A short url code or alias is required")
            .NotNull()
                .WithMessage("A short url code or alias is required")
            .Length(1, 100)
                .WithMessage("A short url code or alias should have between 1 and 100 characters")
            .Must(ApiDataRequestValidator.MustOnlyContainAllowedCharacters)
                .WithMessage("Invalid characters for URL Alias");

        return validator.Validate(shortUrlCode);
    }
}
