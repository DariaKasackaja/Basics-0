using Basics_0.Services;
using Xunit;

namespace Basics.Test;

public class StringFormatterTest
{
    [Fact]
    public void FormatName_WithValidNames_ReturnsFormattedString()
    {
        // Arrange
        var formatter = new StringFormatter();
        string firstName = "John";
        string lastName = "Doe";

        // Act
        var result = formatter.FormatName(firstName, lastName);

        // Assert
        Assert.Equal("DEFAULT: John Doe", result);
    }

    [Fact]
    public void SetPrefix_ChangesPrefixInFormatting()
    {
        // Arrange
        var formatter = new StringFormatter();

        // Act
        formatter.SetPrefix("TEST");
        var result = formatter.FormatName("Jane", "Smith");

        // Assert
        Assert.Equal("TEST: Jane Smith", result);
    }

    [Fact]
    public void CreateEmail_WithValidValues_ReturnsString()
    {
        string userName = "JohnDoe";
        string domain = "example.com";

        var result= StringFormatter.CreateEmail(userName, domain);

        Assert.Equal("JohnDoe@example.com", result);
    }

    [Fact]
    public void RepeatString_ThreeCount()
    {
        string input = "testCount";
        int count = 3;

        var result = StringFormatter.RepeatString(input, count);

        Assert.Equal("testCounttestCounttestCount", result);
    }

};
