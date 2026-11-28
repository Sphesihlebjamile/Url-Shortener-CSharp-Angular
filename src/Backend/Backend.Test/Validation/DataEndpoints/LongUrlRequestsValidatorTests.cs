namespace Backend.Test.Validation.DataEndpoints;

public class LongUrlRequestsValidatorTests
{
    [Theory]
    [InlineData("r")]
    [InlineData("3tg")]
    [InlineData("28fd")]
    [InlineData("SDF3")]
    [InlineData("VBA342")]
    public void ValidateShortUrlCode_WhenValidShortUrlCode_ShouldSucceed(string validShortUrlCode)
    {
        // Arrange & Act
        var result = LongUrlRequestValidator.ValidateShortUrlCodeOrAlias(validShortUrlCode);

        // Assert
        result.ShouldNotBeNull();
        result.IsValid.ShouldBe(true);
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void ValidateShortUrlCode_WhenEmptyShortUrlCode_ShouldFailWithErrorMessage()
    {
        // Arrange
        string invalidShortUrlCode = string.Empty;

        // Act
        var result = LongUrlRequestValidator.ValidateShortUrlCodeOrAlias(invalidShortUrlCode);

        // Assert
        result.ShouldNotBeNull();
        result.IsValid.ShouldBe(false);
        result.Errors.ShouldNotBeEmpty();
        result.Errors.Count.ShouldBe(2);
        result.Errors.Any(x => x.ErrorMessage == "A short url code or alias should have between 1 and 100 characters").ShouldBe(true);
        result.Errors.Any(x => x.ErrorMessage == "A short url code or alias is required").ShouldBe(true);
    }

    [Fact]
    [InlineData(null)]
    public void ValidateShortUrlCode_WhenNullShortUrlCode_ShouldThrowInvalidOperationException()
    {
        // Arrange
        string? invalidShortUrlCode = null;

        // Act & Assert
        var result = Should.Throw<InvalidOperationException>(
            () => LongUrlRequestValidator.ValidateShortUrlCodeOrAlias(invalidShortUrlCode));
        result.ShouldNotBeNull();
        result.Source.ShouldBe("FluentValidation");
    }

    [Theory]
    [InlineData("grNDfKR5vtg7KBT6rohnDT5woP12sNPBJIXPOF1wwNRpZEfsoN4PwfBOHQbhj1knmYmuVDn81A3nRe19r54RTMnZ0fT5BkpRZQhF1346234562456")]
    [InlineData("grNDfKR5vtg7KBT6rohnadfgasdfgDT5woP12sNPBJIXPadfgOF1wwNRpZEfsoN4PwfBOHQbhj1knmYmuVDn81A3nRe19r54RTMnZ0fT5BkpRZQsdfasgdhF1346234562456")]
    [InlineData("grNDfKR5vtwerter3465567yshadfagdfagasdg7KBT6rohnDT5woP12sNPBJIXPOF1wwNRpZEfsoN4PwfBOHQbhj1knmYmuVDn81A3nRe19r54RTMnZ0fT5BkpRZQhF1346234562456")]
    public void ValidateShortUrlCode_WhenInvalidShortUrlCode_ShouldFail(string invalidShortUrlCode)
    {
        // Arrange & Act
        var result = LongUrlRequestValidator.ValidateShortUrlCodeOrAlias(invalidShortUrlCode);

        // Assert
        result.ShouldNotBeNull();
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldNotBeEmpty();
        result.Errors.Count.ShouldBe(1);
        result.Errors.ElementAt(0).ErrorMessage.ShouldBe("A short url code or alias should have between 1 and 100 characters");
    }
}
