using Weather.Api;

namespace Weather.Tests;

public class DateParserTests
{
    [Theory]
    [InlineData("02/27/2021", "2021-02-27")]
    [InlineData("June 2, 2022", "2022-06-02")]
    [InlineData("Jul-13-2020", "2020-07-13")]
    public void Parses_valid_dates(string raw, string expected)
    {
        Assert.True(DateParser.TryParse(raw, out var date));
        Assert.Equal(expected, date.ToString("O"));
    }

    [Fact]
    public void Rejects_April_31() =>
        Assert.False(DateParser.TryParse("April 31, 2022", out _));
}