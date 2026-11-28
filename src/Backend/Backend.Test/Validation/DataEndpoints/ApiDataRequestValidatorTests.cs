namespace Backend.Test.Validation.DataEndpoints;

public class ApiDataRequestValidatorTests
{
    private static IHostEnvironment _hostEnvironment = new FakeHostEnvironment(Environments.Staging);
    private readonly IValidator<ApiDataRequest> _validator = new ApiDataRequestValidator(_hostEnvironment);
    
    [Fact]
    public async Task ValidateAsync_WhenNoLongUrlProvided_ShouldFailWithErrors()
    {
        // Arrange
        var request = new ApiDataRequest();

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Errors.ShouldNotBeEmpty();
        result.IsValid.ShouldBeFalse();
        result.Errors.Count.ShouldBe(2);
        result.Errors.ElementAt(0).ErrorMessage.ShouldBe("'Long Url' must not be empty.");
        result.Errors.ElementAt(1).ErrorMessage.ShouldBe("A long URL is required");
    }

    [Fact]
    public async Task ValidateAsync_WhenLongUrlTooShort_ShouldFailWithError()
    {
        // Arrange
        var request = new ApiDataRequest()
        {
            LongUrl = "Short"
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Errors.ShouldNotBeEmpty();
        result.IsValid.ShouldBeFalse();
        result.Errors.Count.ShouldBe(1);
        result.Errors.ElementAt(0).ErrorMessage.ShouldBe("The long URL must be at least 10 characters long");
    }

    [Fact]
    public async Task ValidateAsync_WhenLongUrlTooLong_ShouldFailWithError()
    {
        // Arrange
        var longText = "";
        while(longText.Length < 1002)
        {
            longText += "s";
        }
        var request = new ApiDataRequest()
        {
            LongUrl = longText
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Errors.ShouldNotBeEmpty();
        result.IsValid.ShouldBeFalse();
        result.Errors.Count.ShouldBe(1);
        result.Errors.ElementAt(0).ErrorMessage.ShouldBe("The long URL must not exceed 1000 characters");
    }

    [Fact]
    public async Task ValidateAsync_WhenValidInput_ShouldSucceedWithoutError()
    {
        // Arrange
        var request = new ApiDataRequest()
        {
            LongUrl = "https://shortUrlGenerator.co.za/ThisIsALongEnoughUrlBySketch"
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Errors.ShouldBeEmpty();
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("Sketch_123", true)]
    [InlineData("Sketch-123", false)]
    [InlineData("Sketch.123", false)]
    [InlineData("Sketch 123", false)]
    [InlineData("Sketches@123", false)]
    [InlineData("Aliasé$123", false)]
    public async Task ValidateAsync_WhenAliasContainsUnsupportedCharacters_ShouldValidateAllowedCharacters(
        string alias,
        bool expectedToBeValid)
    {
        // Arrange
        var request = new ApiDataRequest()
        {
            LongUrl = "https://shortUrlGenerator.co.za/ThisIsALongEnoughUrlBySketch",
            Alias = alias
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.IsValid.ShouldBe(expectedToBeValid);
        if (expectedToBeValid)
        {
            result.Errors.ShouldBeEmpty();
        }
        else
        {
            result.Errors.ShouldContain(error => error.ErrorMessage == "Invalid characters for URL Alias");
        }
    }

    [Theory]
    [InlineData("https://gsdfgsdfgsdfg")]
    [InlineData("ftp://example.com/path")]
    [InlineData("https://-invalid.com/path")]
    public async Task ValidateAsync_WhenLongUrlHasInvalidFormat_ShouldFailWithError(string longUrl)
    {
        // Arrange
        var request = new ApiDataRequest()
        {
            LongUrl = longUrl
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error =>
            error.ErrorMessage == "The long URL must be a valid HTTP or HTTPS URL with a valid domain");
    }
}
